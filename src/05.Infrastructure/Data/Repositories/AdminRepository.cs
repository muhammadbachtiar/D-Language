using Microsoft.EntityFrameworkCore;
using MyApp.Infrastructure.Data;
using MyApp.Shared.DTOs;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Infrastructure.Repositories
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

            var salesChart = await GetSalesChartDataAsync();

            return new DashboardDto
            {
                TotalUsers = totalUsers,
                TotalActiveUsers = totalActiveUsers,
                TotalCategories = totalCategories,
                TotalCourses = totalCourses,
                TotalPaymentMethods = totalPaymentMethods,
                TotalInvoices = totalInvoices,
                TotalRevenue = totalRevenue,
                SalesChart = salesChart
            };
        }

        public async Task<SalesChartDto> GetSalesChartDataAsync()
        {
            var availableYears = await _context.Invoices
                .Select(i => i.PaidAt.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToListAsync();

            return new SalesChartDto
            {
                AvailableYears = availableYears
            };
        }

        public async Task<List<CategorySalesDataDto>> GetCategorySalesDataAsync(int year)
        {
            var query = _context.InvoiceItems
                .Where(ii => ii.Invoice != null
                            && ii.Course != null
                            && ii.Course.Category != null
                            && ii.Invoice.PaidAt.Year == year)
                .Include(ii => ii.Invoice)
                .Include(ii => ii.Course)
                    .ThenInclude(c => c!.Category);

            var grouped = await query
                .GroupBy(ii => new
                {
                    CategoryTitle = ii.Course!.Category!.Title,
                    Month = ii.Invoice!.PaidAt.Month
                })
                .Select(g => new
                {
                    g.Key.CategoryTitle,
                    g.Key.Month,
                    Count = g.Count()
                })
                .ToListAsync();

            var categorySalesData = grouped
                .GroupBy(x => x.CategoryTitle)
                .Select(g => new CategorySalesDataDto
                {
                    CategoryTitle = g.Key,
                    MonthlySales = Enumerable.Range(1, 12)
                        .Select(month => new MonthlySalesDto
                        {
                            Month = month,
                            Count = g.FirstOrDefault(x => x.Month == month)?.Count ?? 0
                        })
                        .ToList()
                })
                .ToList();

            return categorySalesData;
        }
    }
}