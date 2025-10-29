using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using MyApp.Shared.DTOs;
using System.Net.Http.Json;
using MyApp.Base;

namespace MyApp.Client.ApiClients.Auth;

public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private readonly ProtectedLocalStorage _protectedLocalStorage;
    private readonly HttpClient _httpClient;
    private CancellationTokenSource? _refreshTimer;
    private string? _lastKnownToken;

    public CustomAuthStateProvider(ProtectedLocalStorage protectedLocalStorage, HttpClient httpClient)
    {
        _protectedLocalStorage = protectedLocalStorage;
        _httpClient = httpClient;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            // SAFE GUARD: Skip during prerendering
            var tokenResult = await SafeGetFromStorage("authToken");
            
            if (string.IsNullOrEmpty(tokenResult))
            {
                Console.WriteLine("No token found - returning anonymous");
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            var token = tokenResult;

            if (!IsTokenValid(token))
            {
                Console.WriteLine("Token invalid - returning anonymous (not forcing logout during prerender)");
                // DON'T force logout during prerendering - just return anonymous
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            _lastKnownToken = token;
            var user = BuildClaimsPrincipal(token);
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            StartSilentRefresh(token);

            Console.WriteLine($"User authenticated: {user.Identity?.Name ?? "Unknown"}");
            return new AuthenticationState(user);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetAuthenticationStateAsync: {ex.Message}");
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }
    }

    // Helper method to safely get from storage during prerendering
    private async Task<string?> SafeGetFromStorage(string key)
    {
        try
        {
            var result = await _protectedLocalStorage.GetAsync<string>(key);
            return result.Success ? result.Value : null;
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("JavaScript interop"))
        {
            // During prerendering, JS interop not available
            Console.WriteLine($"PRERENDERING: JS Interop not available for {key}");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Storage error for {key}: {ex.Message}");
            return null;
        }
    }

    private async Task SafeSetInStorage(string key, string value)
    {
        try
        {
            await _protectedLocalStorage.SetAsync(key, value);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("JavaScript interop"))
        {
            Console.WriteLine($"PRERENDERING: Cannot set {key} during prerender");
        }
    }

    private async Task SafeDeleteFromStorage(string key)
    {
        try
        {
            await _protectedLocalStorage.DeleteAsync(key);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("JavaScript interop"))
        {
            Console.WriteLine($"PRERENDERING: Cannot delete {key} during prerender");
        }
    }

    public async Task NotifyUserAuthenticationAsync(string token)
    {
        try
        {
            await SafeSetInStorage("authToken", token);
            _lastKnownToken = token;
            var user = BuildClaimsPrincipal(token);
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
            StartSilentRefresh(token);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error notifying authentication: {ex.Message}");
        }
    }

    public async Task NotifyUserLogoutAsync()
    {
        StopSilentRefresh();
        _lastKnownToken = null;
        await SafeDeleteFromStorage("authToken");
        await SafeDeleteFromStorage("refreshToken");

        var identity = new ClaimsIdentity();
        var user = new ClaimsPrincipal(identity);

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
    }
    
    private ClaimsPrincipal BuildClaimsPrincipal(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);
        var claims = new List<Claim>();

        foreach (var claim in jwtToken.Claims)
        {
            if (claim.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" ||
                claim.Type == "role")
            {
                claims.Add(new Claim(ClaimTypes.Role, claim.Value));
            }
            claims.Add(claim);
        }

        var identity = new ClaimsIdentity(claims, "jwt");
        return new ClaimsPrincipal(identity);
    }

    private bool IsTokenValid(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            if (!handler.CanReadToken(token))
                return false;

            var jwtToken = handler.ReadJwtToken(token);
            return jwtToken.ValidTo > DateTime.UtcNow;
        }
        catch
        {
            return false;
        }
    }

    private void StartSilentRefresh(string token)
    {
        StopSilentRefresh();

        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);
        
        var expiresIn = jwtToken.ValidTo - DateTime.UtcNow;
        var refreshIn = expiresIn.TotalSeconds - 60;

        if (refreshIn > 0)
        {
            _refreshTimer = new CancellationTokenSource();
            _ = RefreshTokenSilentlyAsync(refreshIn, _refreshTimer.Token);
        }
    }

    private void StopSilentRefresh()
    {
        _refreshTimer?.Cancel();
        _refreshTimer?.Dispose();
        _refreshTimer = null;
    }

    private async Task RefreshTokenSilentlyAsync(double delaySeconds, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(delaySeconds), cancellationToken);

            var refreshToken = await SafeGetFromStorage("refreshToken");
            
            if (string.IsNullOrEmpty(refreshToken))
            {
                await NotifyUserLogoutAsync();
                return;
            }

            var refreshResponse = await _httpClient.PostAsJsonAsync("api/auth/refresh-token", 
                new { AccessToken = _lastKnownToken, RefreshToken = refreshToken }, cancellationToken);

            if (refreshResponse.IsSuccessStatusCode)
            {
                var result = await refreshResponse.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>(cancellationToken: cancellationToken);
                
                if (result?.Data?.AccessToken != null)
                {
                    await SafeSetInStorage("authToken", result.Data.AccessToken);

                    if (!string.IsNullOrEmpty(result.Data.RefreshToken))
                    {
                        await SafeSetInStorage("refreshToken", result.Data.RefreshToken);
                        Console.WriteLine("New refresh token stored.");
                    }

                    await NotifyUserAuthenticationAsync(result.Data.AccessToken);
                    
                    Console.WriteLine("Token refreshed silently");
                    return;
                }
            }

            Console.WriteLine("Silent refresh failed - logging out");
            await NotifyUserLogoutAsync();
        }
        catch (OperationCanceledException)
        {
            // Normal cancellation
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in silent refresh: {ex.Message}");
            await NotifyUserLogoutAsync();
        }
    }

    public async Task<bool> ValidateCurrentTokenAsync()
    {
        try
        {
            var token = await SafeGetFromStorage("authToken");
            if (string.IsNullOrEmpty(token))
                return false;

            return IsTokenValid(token);
        }
        catch
        {
            return false;
        }
    }
}