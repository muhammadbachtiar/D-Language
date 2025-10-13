using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace MyApp.BlazorUI.Services
{
    public interface ICategoryApiService
    {
        Task<ApiResponse<IEnumerable<CategoryDto>>?> GetAllCategorysAsync();
        Task<ApiResponse<CategoryDto>?> GetCategoryByIdAsync(int id);
        Task<ApiResponse<CategoryDto>?> CreateCategoryAsync(CreateCategoryDto createDto);
        Task<ApiResponse<CategoryDto>?> UpdateCategoryAsync(int id, UpdateCategoryDto updateDto);
        Task<bool> DeleteCategoryAsync(int id);
    }

    public class CategoryApiService : ICategoryApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CategoryApiService> _logger;
        private readonly ProtectedLocalStorage _localStorage;

        public CategoryApiService(
            HttpClient httpClient, 
            ILogger<CategoryApiService> logger, 
            ProtectedLocalStorage localStorage)
        {
            _httpClient = httpClient;
            _logger = logger;
            _localStorage = localStorage;
        }

        private async Task SetAuthorizationHeaderAsync()
        {
            try
            {
                var tokenResult = await _localStorage.GetAsync<string>("authToken");
                
                if (tokenResult.Success && !string.IsNullOrEmpty(tokenResult.Value))
                {
                    _httpClient.DefaultRequestHeaders.Authorization = 
                        new AuthenticationHeaderValue("Bearer", tokenResult.Value);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting authorization header");
            }
        }

        public async Task<ApiResponse<IEnumerable<CategoryDto>>?> GetAllCategorysAsync()
        {
            try
            {
                await SetAuthorizationHeaderAsync();

                var response = await _httpClient.GetAsync("api/categories");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get categories: {StatusCode}", response.StatusCode);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<CategoryDto>>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching categories");
                return null;
            }
        }

        public async Task<ApiResponse<CategoryDto>?> GetCategoryByIdAsync(int id)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.GetAsync($"api/categories/{id}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get payment method {Id}: {StatusCode}", id, response.StatusCode);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<CategoryDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching payment method with ID: {Id}", id);
                return null;
            }
        }

        public async Task<ApiResponse<CategoryDto>?> CreateCategoryAsync(CreateCategoryDto createDto)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.PostAsJsonAsync("api/categories", createDto);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to create payment method: {StatusCode} - {Content}", 
                        response.StatusCode, errorContent);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<CategoryDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment method");
                return null;
            }
        }

        public async Task<ApiResponse<CategoryDto>?> UpdateCategoryAsync(int id, UpdateCategoryDto updateDto)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.PutAsJsonAsync($"api/categories/{id}", updateDto);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to update payment method {Id}: {StatusCode} - {Content}", 
                        id, response.StatusCode, errorContent);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<CategoryDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating payment method with ID: {Id}", id);
                return null;
            }
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.DeleteAsync($"api/categories/{id}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to delete payment method {Id}: {StatusCode}", id, response.StatusCode);
                }
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting payment method with ID: {Id}", id);
                return false;
            }
        }
    }
}