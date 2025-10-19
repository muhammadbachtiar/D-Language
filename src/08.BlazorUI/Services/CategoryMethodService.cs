using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace MyApp.BlazorUI.Services
{
    public interface ICategoryApiService
    {
        Task<ApiResponse<IEnumerable<CategoryDto>>?> GetAllCategorysAsync(CategoryFilterParameters? filter = null);
        Task<ApiResponse<CategoryDto>?> GetCategoryByIdAsync(int id);
        Task<ApiResponse<CategoryDto>?> CreateCategoryAsync(CreateCategoryDto createDto);
        Task<ApiResponse<CategoryDto>?> UpdateCategoryAsync(int id, UpdateCategoryDto updateDto);
        Task<bool> RestoreCategoryAsync(int id);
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

        public async Task<ApiResponse<IEnumerable<CategoryDto>>?> GetAllCategorysAsync(CategoryFilterParameters? filter = null)
        {
            try
            {
                var queryParameters = new List<string>();

                if (filter?.IsActive.HasValue == true)
                {
                    queryParameters.Add($"isActive={filter.IsActive.Value}");
                }

                if (!string.IsNullOrWhiteSpace(filter?.SearchTerm))
                {
                    queryParameters.Add($"searchTerm={Uri.EscapeDataString(filter.SearchTerm)}");
                }

                var queryString = queryParameters.Any() ? $"?{string.Join("&", queryParameters)}" : string.Empty;
                var requestUri = $"api/categories{queryString}";

                var response = await _httpClient.GetAsync(requestUri);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get categories: {StatusCode}", response.StatusCode);
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        return new ApiResponse<IEnumerable<CategoryDto>>
                        {
                            Success = false,
                            Message = "Belum ada kategori yang ditambahkan",
                            Data = new List<CategoryDto>()
                        };
                    }
                    return null;
                }

                var result = await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<CategoryDto>>>();
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching categories");
                return new ApiResponse<IEnumerable<CategoryDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving categories",
                    Data = new List<CategoryDto>()
                };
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

        public async Task<bool> RestoreCategoryAsync(int id)
        {
            try
            {
                var response = await _httpClient.PutAsync($"api/categories/restore/{id}", null);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to restore category {Id}: {StatusCode}", id, response.StatusCode);
                }

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error restoring category with ID: {Id}", id);
                return false;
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