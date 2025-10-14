using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace MyApp.BlazorUI.Services
{
    public interface ICourseApiService
    {
        Task<ApiResponse<IEnumerable<CourseDto>>?> GetAllCoursesAsync();
        Task<ApiResponse<CourseDto>?> GetCourseByIdAsync(int id);
        Task<ApiResponse<CourseDto>?> CreateCourseAsync(CreateCourseDto createDto);
        Task<ApiResponse<CourseDto>?> UpdateCourseAsync(int id, UpdateCourseDto updateDto);
        Task<bool> DeleteCourseAsync(int id);
    }

    public class CourseApiService : ICourseApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CourseApiService> _logger;
        private readonly ProtectedLocalStorage _localStorage;

        public CourseApiService(
            HttpClient httpClient, 
            ILogger<CourseApiService> logger, 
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

        public async Task<ApiResponse<IEnumerable<CourseDto>>?> GetAllCoursesAsync()
        {
            try
            {
                await SetAuthorizationHeaderAsync();

                var response = await _httpClient.GetAsync("api/courses");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get courses: {StatusCode}", response.StatusCode);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<CourseDto>>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching courses");
                return null;
            }
        }

        public async Task<ApiResponse<CourseDto>?> GetCourseByIdAsync(int id)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.GetAsync($"api/courses/{id}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get course {Id}: {StatusCode}", id, response.StatusCode);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<CourseDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching course with ID: {Id}", id);
                return null;
            }
        }

        public async Task<ApiResponse<CourseDto>?> CreateCourseAsync(CreateCourseDto createDto)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.PostAsJsonAsync("api/courses", createDto);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to create course: {StatusCode} - {Content}", 
                        response.StatusCode, errorContent);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<CourseDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating course");
                return null;
            }
        }

        public async Task<ApiResponse<CourseDto>?> UpdateCourseAsync(int id, UpdateCourseDto updateDto)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.PutAsJsonAsync($"api/courses/{id}", updateDto);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to update course {Id}: {StatusCode} - {Content}", 
                        id, response.StatusCode, errorContent);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<CourseDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating course with ID: {Id}", id);
                return null;
            }
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.DeleteAsync($"api/courses/{id}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to delete course {Id}: {StatusCode}", id, response.StatusCode);
                }
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting course with ID: {Id}", id);
                return false;
            }
        }
    }
}