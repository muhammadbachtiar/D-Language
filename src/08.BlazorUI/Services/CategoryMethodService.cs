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

        public CategoryApiService(
            HttpClient httpClient, 
            ILogger<CategoryApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ApiResponse<IEnumerable<CategoryDto>>?> GetAllCategorysAsync()
        {
            try
            {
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
                var response = await _httpClient.GetAsync($"api/categories/{id}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get category {Id}: {StatusCode}", id, response.StatusCode);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<CategoryDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching category with ID: {Id}", id);
                return null;
            }
        }

        public async Task<ApiResponse<CategoryDto>?> CreateCategoryAsync(CreateCategoryDto createDto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/categories", createDto);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to create category: {StatusCode} - {Content}", 
                        response.StatusCode, errorContent);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<CategoryDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category");
                return null;
            }
        }

        public async Task<ApiResponse<CategoryDto>?> UpdateCategoryAsync(int id, UpdateCategoryDto updateDto)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/categories/{id}", updateDto);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to update category {Id}: {StatusCode} - {Content}", 
                        id, response.StatusCode, errorContent);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<CategoryDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category with ID: {Id}", id);
                return null;
            }
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/categories/{id}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to delete category {Id}: {StatusCode}", id, response.StatusCode);
                }
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category with ID: {Id}", id);
                return false;
            }
        }
    }
}