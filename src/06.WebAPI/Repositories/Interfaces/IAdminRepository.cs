using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Repositories.Interfaces
{
    public interface IAdminRepository
    {
        Task<DashboardDto> GetDashboardSummaryAsync();
    }
}