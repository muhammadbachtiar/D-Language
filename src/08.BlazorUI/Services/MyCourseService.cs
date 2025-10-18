using MyApp.WebAPI.DTOs;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using MyApp.WebAPI.Models;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace MyApp.BlazorUI.Services
{
    public interface IMyCourseService
    {
        Task<ApiResponse<IEnumerable<MyCourseDto>>?> GetMyCoursesAsync();
    }

    public class MyCourseService : IMyCourseService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<MyCourseService> _logger;

        public MyCourseService(
            HttpClient httpClient, 
            ILogger<MyCourseService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ApiResponse<IEnumerable<MyCourseDto>>?> GetMyCoursesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/MyCourses/my-courses");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get my courses: {StatusCode}", response.StatusCode);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<MyCourseDto>>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching my courses");
                return null;
            }
        }
    }
}