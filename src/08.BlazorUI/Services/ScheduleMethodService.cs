using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace MyApp.BlazorUI.Services
{
    public interface IScheduleApiService
    {
        Task<ApiResponse<IEnumerable<ScheduleDto>>?> GetAllSchedulesAsync(int? courseId);
        Task<ApiResponse<ScheduleDto>?> GetScheduleByIdAsync(int id);
        Task<ApiResponse<ScheduleDto>?> CreateScheduleAsync(CreateScheduleDto createDto);
        Task<ApiResponse<ScheduleDto>?> UpdateScheduleAsync(int id, UpdateScheduleDto updateDto);
        Task<bool> DeleteScheduleAsync(int id);
    }

    public class ScheduleApiService : IScheduleApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ScheduleApiService> _logger;
        private readonly ProtectedLocalStorage _localStorage;

        public ScheduleApiService(
            HttpClient httpClient, 
            ILogger<ScheduleApiService> logger, 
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

        public async Task<ApiResponse<IEnumerable<ScheduleDto>>?> GetAllSchedulesAsync(int? courseId)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                string url = "api/schedules";
                if (courseId.HasValue)
                {
                    url += $"?courseId={courseId.Value}";
                }

                var response = await _httpClient.GetAsync(url);
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get schedules: {StatusCode}", response.StatusCode);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<ScheduleDto>>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching schedules");
                return null;
            }
        }

        public async Task<ApiResponse<ScheduleDto>?> GetScheduleByIdAsync(int id)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.GetAsync($"api/schedules/{id}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get schedule {Id}: {StatusCode}", id, response.StatusCode);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<ScheduleDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching schedule with ID: {Id}", id);
                return null;
            }
        }

        public async Task<ApiResponse<ScheduleDto>?> CreateScheduleAsync(CreateScheduleDto createDto)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.PostAsJsonAsync("api/schedules", createDto);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to create schedule: {StatusCode} - {Content}", 
                        response.StatusCode, errorContent);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<ScheduleDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating schedule");
                return null;
            }
        }

        public async Task<ApiResponse<ScheduleDto>?> UpdateScheduleAsync(int id, UpdateScheduleDto updateDto)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.PutAsJsonAsync($"api/schedules/{id}", updateDto);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to update schedule {Id}: {StatusCode} - {Content}", 
                        id, response.StatusCode, errorContent);
                    return null;
                }
                
                return await response.Content.ReadFromJsonAsync<ApiResponse<ScheduleDto>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating schedule with ID: {Id}", id);
                return null;
            }
        }

        public async Task<bool> DeleteScheduleAsync(int id)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                
                var response = await _httpClient.DeleteAsync($"api/schedules/{id}");
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to delete schedule {Id}: {StatusCode}", id, response.StatusCode);
                }
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting schedule with ID: {Id}", id);
                return false;
            }
        }
    }
}