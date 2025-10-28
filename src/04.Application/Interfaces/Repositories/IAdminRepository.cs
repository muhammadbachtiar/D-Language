using MyApp.Shared.DTOs;

namespace MyApp.Application.Interfaces.Repositories
{
    public interface IAdminRepository
    {
        Task<DashboardDto> GetDashboardSummaryAsync();
        Task<SalesChartDto> GetSalesChartDataAsync();
        Task<List<CategorySalesDataDto>> GetCategorySalesDataAsync(int year);
    }
}