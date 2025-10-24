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
        Task<List<CategorySalesDataDto>?> GetCategorySalesDataAsync(int year);
    }

    public class DashboardApiService : IDashboardApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<DashboardApiService> _logger;
        public DashboardApiService(
            HttpClient httpClient,
            ILogger<DashboardApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<DashboardDto?> GetDashboardSummaryAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/admin/dashboard-summary");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var result = JsonSerializer.Deserialize<ApiResponse<DashboardDto>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return result?.Data;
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

        public async Task<List<CategorySalesDataDto>?> GetCategorySalesDataAsync(int year)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/admin/category-sales/{year}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    var result = JsonSerializer.Deserialize<ApiResponse<List<CategorySalesDataDto>>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return result?.Data;
                }

                _logger.LogWarning("Category sales data request failed: {StatusCode}", response.StatusCode);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching category sales data");
                return null;
            }
        }

    }
}