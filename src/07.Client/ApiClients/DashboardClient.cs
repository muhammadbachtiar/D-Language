using Microsoft.Extensions.Logging;
using MyApp.Client.ApiClients.Interfaces;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Text.Json;


namespace MyApp.Client.ApiClients
{
  

    public class DashboardApiClient : IDashboardApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<DashboardApiClient> _logger;
        public DashboardApiClient(
            HttpClient httpClient,
            ILogger<DashboardApiClient> logger)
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