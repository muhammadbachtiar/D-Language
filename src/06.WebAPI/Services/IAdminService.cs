using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Services
{
    public interface IAdminService
    {
        Task<DashboardDto> GetDashboardSummaryAsync();
    }
}