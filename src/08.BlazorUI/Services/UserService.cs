using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Text.Json;

namespace MyApp.BlazorUI.Services
{
    public interface IUserApiService
    {
        Task<PagedResponse<IEnumerable<UserDto>>?> GetAllUsersAsync(int pageNumber = 1, int pageSize = 10, string? role = null, string? searchTerm = null);
        Task<ApiResponse<UserDto>?> GetUserByIdAsync(int id);
        Task<ApiResponse<UserDto>?> CreateUserAdminAsync(CreateUserAdminDto createUserAdminDto);
        Task<ApiResponse<UserDto>?> UpdateUserAsync(int id, UpdateUserDto updateUserDto);
        Task<bool> DeleteUserAsync(int id);
    }

    public class UserApiService : IUserApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<UserApiService> _logger;

        public UserApiService(HttpClient httpClient, ILogger<UserApiService> logger )
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<PagedResponse<IEnumerable<UserDto>>?> GetAllUsersAsync(int pageNumber = 1, int pageSize = 10, string? role = null, string? searchTerm = null)
        {
            try
            {
                var url = $"api/users?pageNumber={pageNumber}&pageSize={pageSize}";
                
                if (!string.IsNullOrEmpty(role))
                {
                    url += $"&role={role}";
                }
                
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    url += $"&searchTerm={Uri.EscapeDataString(searchTerm)}";
                }
                
                var response = await _httpClient.GetAsync(url);
                
                _logger.LogInformation("GetAllUsers Response: {StatusCode}", response.StatusCode);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("API Error: {StatusCode} - {Content}", response.StatusCode, errorContent);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<PagedResponse<IEnumerable<UserDto>>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all users");
                return null;
            }
        }

        public async Task<ApiResponse<UserDto>?> GetUserByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/users/{id}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get user {UserId}: {StatusCode}", id, response.StatusCode);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching user with ID: {UserId}", id);
                return null;
            }
        }

        public async Task<ApiResponse<UserDto>?> CreateUserAdminAsync(CreateUserAdminDto createUserAdminDto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/users/create-admin", createUserAdminDto);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to create admin: {StatusCode} - {Content}", response.StatusCode, errorContent);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user by admin");
                return null;
            }
        }

        public async Task<ApiResponse<UserDto>?> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/users/{id}", updateUserDto);
                var responseContent = await response.Content.ReadAsStringAsync();

                _logger.LogInformation("UpdateUser response {StatusCode}: {Content}", response.StatusCode, responseContent);

                var apiResponse = JsonSerializer.Deserialize<ApiResponse<UserDto>>(
                    responseContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Update user failed: {Message}", apiResponse?.Message ?? "No message from server");
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<UserDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user with ID: {UserId}", id);
                return null;
            }
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/users/{id}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to delete user {UserId}: {StatusCode}", id, response.StatusCode);
                }
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user with ID: {UserId}", id);
                return false;
            }
        }
    }
}