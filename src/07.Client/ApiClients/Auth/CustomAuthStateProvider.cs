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
            var tokenResult = await _protectedLocalStorage.GetAsync<string>("authToken");

            if (!tokenResult.Success || string.IsNullOrEmpty(tokenResult.Value))
            {
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            var token = tokenResult.Value;

            if (!IsTokenValid(token))
            {
                await NotifyUserLogoutAsync();
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            _lastKnownToken = token;
            var user = BuildClaimsPrincipal(token);
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Start silent refresh background task
            StartSilentRefresh(token);

            return new AuthenticationState(user);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetAuthenticationStateAsync: {ex.Message}");
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }
    }

    public async Task NotifyUserAuthenticationAsync(string token)
    {
        try
        {
            await _protectedLocalStorage.SetAsync("authToken", token);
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
        await _protectedLocalStorage.DeleteAsync("authToken");
        await _protectedLocalStorage.DeleteAsync("refreshToken");

        var identity = new ClaimsIdentity();
        var user = new ClaimsPrincipal(identity);

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
    }
    
    private static ClaimsPrincipal BuildClaimsPrincipal(string token)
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

    private static bool IsTokenValid(string token)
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
        
        // Refresh 1 menit sebelum expired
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

            var refreshTokenResult = await _protectedLocalStorage.GetAsync<string>("refreshToken");
            
            if (!refreshTokenResult.Success || string.IsNullOrEmpty(refreshTokenResult.Value))
            {
                await NotifyUserLogoutAsync();
                return;
            }

            var refreshResponse = await _httpClient.PostAsJsonAsync("api/auth/refresh-token", 
                new { AccessToken = _lastKnownToken, RefreshToken = refreshTokenResult.Value }, cancellationToken);

            if (refreshResponse.IsSuccessStatusCode)
            {
                var result = await refreshResponse.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>(cancellationToken: cancellationToken);
                
                if (result?.Data?.AccessToken != null)
                {
                    // Simpan Access Token BARU
                    await _protectedLocalStorage.SetAsync("authToken", result.Data.AccessToken);

                    // Cek dan simpan Refresh Token BARU jika ada
                    if (!string.IsNullOrEmpty(result.Data.RefreshToken))
                    {
                        await _protectedLocalStorage.SetAsync("refreshToken", result.Data.RefreshToken);
                        Console.WriteLine("🔄 New refresh token stored.");
                    }
                    else
                    {
                        Console.WriteLine("ℹ️ Server did not return a new refresh token.");
                    }

                    await NotifyUserAuthenticationAsync(result.Data.AccessToken);
                    
                    Console.WriteLine("✅ Token refreshed silently");
                    return;
                }
            }

            // Refresh failed = logout
            Console.WriteLine("⚠️ Silent refresh failed - logging out");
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
            var tokenResult = await _protectedLocalStorage.GetAsync<string>("authToken");
            if (!tokenResult.Success || string.IsNullOrEmpty(tokenResult.Value))
                return false;

            return IsTokenValid(tokenResult.Value);
        }
        catch
        {
            return false;
        }
    }
}