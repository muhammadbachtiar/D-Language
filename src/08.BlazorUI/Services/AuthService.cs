
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Components.Authorization;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;

namespace MyApp.BlazorUI.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginRequestDto request);
    Task<AuthResponseDto?> RegisterAsync(RegisterRequestDto request);
    Task<UserDto?> GetCurrentUserAsync();
    Task<AuthResponseDto?> ResendConfirmationEmailAsync(string email);
    Task<bool> CheckEmailConfirmedAsync(string email);
    Task LogoutAsync();
}

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;
    private readonly ProtectedLocalStorage _localStorage;
    private readonly AuthenticationStateProvider _authStateProvider;

    public AuthService(HttpClient httpClient, ProtectedLocalStorage localStorage, AuthenticationStateProvider authStateProvider)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
        _authStateProvider = authStateProvider;
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);
            
            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
            
            if (response.IsSuccessStatusCode && apiResponse?.Success == true && apiResponse.Data != null)
            {
                await _localStorage.SetAsync("authToken", apiResponse.Data.AccessToken);
                await _localStorage.SetAsync("refreshToken", apiResponse.Data.RefreshToken);
                
                _httpClient.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", apiResponse.Data.AccessToken);

                await ((CustomAuthStateProvider)_authStateProvider).NotifyUserAuthenticationAsync(apiResponse.Data.AccessToken);

                return apiResponse.Data;
            }
            
            return apiResponse?.Data ?? new AuthResponseDto 
            { 
                Success = false, 
                Message = apiResponse?.Message ?? "Login failed" 
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception in LoginAsync: {ex.Message}");
            return new AuthResponseDto 
            { 
                Success = false, 
                Message = "Network error. Please try again." 
            };
        }
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterRequestDto request)
    {
        try
        {
            Console.WriteLine($"Attempting registration for: {request.Email}");

            var response = await _httpClient.PostAsJsonAsync("/api/auth/register", request);

            Console.WriteLine($"Response Status: {response.StatusCode}");

            var responseContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Response Content: {responseContent}");

            if (response.IsSuccessStatusCode)
            {
                var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
                Console.WriteLine($"API Success: {apiResponse?.Success}, Message: {apiResponse?.Data?.Message}");
                return apiResponse?.Data;
            }
            else
            {
                var errorResponse = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
                Console.WriteLine($"API Error: {errorResponse?.Message}");
                return errorResponse?.Data ?? new AuthResponseDto
                {
                    Success = false,
                    Message = errorResponse?.Message ?? "Registration failed"
                };
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception in RegisterAsync: {ex.Message}");
            throw;
        }
    }
    
    public async Task<UserDto?> GetCurrentUserAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/auth/profile");

            if (response.IsSuccessStatusCode)
            {
                var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
                return apiResponse?.Data;
            }

            // If unauthorized, logout
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                Console.WriteLine("Received 401, logging out...");
                await LogoutAsync();
            }

            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting current user: {ex.Message}");
            await LogoutAsync();
            return null;
        }
    }

    public async Task LogoutAsync()
    {
        await _localStorage.DeleteAsync("authToken");
        await _localStorage.DeleteAsync("refreshToken");

        _httpClient.DefaultRequestHeaders.Authorization = null;

        await ((CustomAuthStateProvider)_authStateProvider).NotifyUserLogoutAsync();
    }
    
    public async Task<AuthResponseDto?> ResendConfirmationEmailAsync(string email)
    {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/auth/resend-confirmation", new { Email = email });
                
                var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
                
                if (apiResponse?.Data != null)
                {
                    return apiResponse.Data;
                }
                
                return new AuthResponseDto 
                { 
                    Success = apiResponse?.Success ?? false, 
                    Message = apiResponse?.Message ?? "Failed to resend confirmation email" 
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error resending confirmation: {ex.Message}");
                return new AuthResponseDto 
                { 
                    Success = false, 
                    Message = "Network error. Please try again." 
                };
            }
    }

    public async Task<bool> CheckEmailConfirmedAsync(string email)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/auth/check-email-confirmed?email={Uri.EscapeDataString(email)}");
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
                return result?.Data ?? false;
            }
            
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error checking email status: {ex.Message}");
            return false;
        }
    }


}