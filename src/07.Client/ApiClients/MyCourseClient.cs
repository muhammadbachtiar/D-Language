using MyApp.WebAPI.DTOs;
using System.Net.Http.Json;
using MyApp.WebAPI.Models;
using Microsoft.Extensions.Logging;
using MyApp.Client.ApiClients.Interfaces;

namespace MyApp.Client.ApiClients
{

    public class MyCourseClient : IMyCourseClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<MyCourseClient> _logger;

        public MyCourseClient(
            HttpClient httpClient, 
            ILogger<MyCourseClient> logger)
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