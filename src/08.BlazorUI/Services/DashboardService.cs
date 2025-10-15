using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Text.Json;



namespace MyApp.BlazorUI.Services
{
    public interface IDashboardApiService
    {
        Task<DashboardDto?> GetDashboardSummaryAsync();
    }

    public class DashboardApiService : IDashboardApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<DashboardApiService> _logger;
        private readonly ProtectedLocalStorage _localStorage;

        public DashboardApiService(
            HttpClient httpClient, 
            ILogger<DashboardApiService> logger, 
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

       public async Task<DashboardDto?> GetDashboardSummaryAsync()
{
    try
    {
        await SetAuthorizationHeaderAsync();

        var response = await _httpClient.GetAsync("api/admin/dashboard-summary");

        if (response.IsSuccessStatusCode)
        {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<DashboardDto>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            return result;
        }

        _logger.LogWarning("Dashboard summary request failed: {StatusCode}", response.StatusCode);
        return null;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error fetching dashboard data");
        return null;
    }
}

    }
}