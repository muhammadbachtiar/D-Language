using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Repositories.Interfaces;

namespace MyApp.WebAPI.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly DlanguageDbContext _context;

        public AdminRepository(DlanguageDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardDto> GetDashboardSummaryAsync()
        {
            var totalUsers = await _context.Users
                .CountAsync(u => u.Role == UserRole.User);

            var totalActiveUsers = await _context.Users
                .CountAsync(u => u.Role == UserRole.User && u.IsActive);

            var totalCategories = await _context.Categories
                .CountAsync();

            var totalCourses = await _context.Courses
                .CountAsync();

            var totalPaymentMethods = await _context.PaymentMethods
                .CountAsync(pm => pm.IsActive);

            var totalInvoices = await _context.Invoices
                .CountAsync();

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
    }
}