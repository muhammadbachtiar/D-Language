using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MyApp.BlazorUI.Services;

public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private readonly ProtectedLocalStorage _protectedLocalStorage;
    private readonly HttpClient _httpClient;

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
                Console.WriteLine("No token found");
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            var token = tokenResult.Value;

            // Parse JWT token
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            Console.WriteLine("=== All JWT Claims ===");
            foreach (var claim in jwtToken.Claims)
            {
                Console.WriteLine($"{claim.Type} = {claim.Value}");
            }

            // ✅ Convert claims and normalize role claim
            var claims = new List<Claim>();
            
            foreach (var claim in jwtToken.Claims)
            {
                // ✅ Normalize role claim type
                if (claim.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" ||
                    claim.Type == "role")
                {
                    // Add both original and normalized ClaimTypes.Role
                    claims.Add(new Claim(ClaimTypes.Role, claim.Value));
                    Console.WriteLine($"✅ Added normalized role claim: {ClaimTypes.Role} = {claim.Value}");
                }
                
                // Add original claim
                claims.Add(claim);
            }
            
            // Create identity with claims
            var identity = new ClaimsIdentity(claims, "jwt");
            var user = new ClaimsPrincipal(identity);

            Console.WriteLine($"User IsAuthenticated: {user.Identity?.IsAuthenticated}");
            Console.WriteLine($"User IsInRole(Admin): {user.IsInRole("Admin")}");
            Console.WriteLine($"User IsInRole(User): {user.IsInRole("User")}");

            // Set authorization header
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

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
            
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            
            Console.WriteLine("=== Notifying Authentication - All Claims ===");
            foreach (var claim in jwtToken.Claims)
            {
                Console.WriteLine($"{claim.Type} = {claim.Value}");
            }
            
            // ✅ Convert claims and normalize role claim
            var claims = new List<Claim>();
            
            foreach (var claim in jwtToken.Claims)
            {
                // ✅ Normalize role claim type
                if (claim.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" ||
                    claim.Type == "role")
                {
                    // Add both original and normalized ClaimTypes.Role
                    claims.Add(new Claim(ClaimTypes.Role, claim.Value));
                    Console.WriteLine($"✅ Added normalized role claim: {ClaimTypes.Role} = {claim.Value}");
                }
                
                // Add original claim
                claims.Add(claim);
            }
            
            var identity = new ClaimsIdentity(claims, "jwt");
            var user = new ClaimsPrincipal(identity);

            Console.WriteLine($"After notification - IsInRole(Admin): {user.IsInRole("Admin")}");

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error notifying authentication: {ex.Message}");
        }
    }

    public async Task NotifyUserLogoutAsync()
    {
        await _protectedLocalStorage.DeleteAsync("authToken");
        await _protectedLocalStorage.DeleteAsync("refreshToken");
        
        var identity = new ClaimsIdentity();
        var user = new ClaimsPrincipal(identity);

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
    }
}