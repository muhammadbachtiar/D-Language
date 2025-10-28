using MyApp.WebAPI.DTOs;

namespace MyApp.Client.ApiClients.Interfaces;
public interface IDashboardApiClient
{
    Task<DashboardDto?> GetDashboardSummaryAsync();
    Task<List<CategorySalesDataDto>?> GetCategorySalesDataAsync(int year);
}