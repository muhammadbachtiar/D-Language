using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;


namespace MyApp.WebAPI.Services
{
    public class AdminService : IAdminService
    {
        private readonly DlanguageDbContext _context;
        private readonly ILogger<AdminService> _logger;

        public AdminService(DlanguageDbContext context, ILogger<AdminService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<DashboardDto> GetDashboardSummaryAsync()
        {
            try
            {
                var totalUsers = await _context.Users
                    .CountAsync(u => u.Role == UserRole.User); // Hanya User, bukan Admin

                var totalActiveUsers = await _context.Users
                    .CountAsync(u => u.Role == UserRole.User && u.IsActive);

                var totalCategories = await _context.Categories.CountAsync();
                
                var totalCourses = await _context.Courses.CountAsync();
                
                var totalPaymentMethods = await _context.PaymentMethods
                    .CountAsync(pm => pm.IsActive);

                var totalInvoices = await _context.Invoices.CountAsync();
                
                var totalRevenue = await _context.Invoices
                    .SumAsync(i => (decimal?)i.TotalAmount) ?? 0;

                return new DashboardDto
                {
                    TotalUsers = totalUsers,
                    TotalActiveUsers = totalActiveUsers,
                    TotalCategories = totalCategories,
                    TotalCourses = totalCourses,
                    TotalPaymentMethods = totalPaymentMethods,
                    TotalInvoices = totalInvoices,
                    TotalRevenue = totalRevenue
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard summary");
                throw;
            }
        }

    }
}