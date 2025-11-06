namespace MyApp.Shared.DTOs
{
    public class DashboardDto
    {
        public int TotalUsers { get; set; }
        public int TotalCategories { get; set; }
        public int TotalCourses { get; set; }
        public int TotalPaymentMethods { get; set; }
        public int TotalActiveUsers { get; set; }
        public int TotalInvoices { get; set; }
        public decimal TotalRevenue { get; set; }
        public SalesChartDto? SalesChart { get; set; }
    }

    public class CategorySalesDataDto
    {
        public string CategoryTitle { get; set; } = string.Empty;
        public List<MonthlySalesDto> MonthlySales { get; set; } = new();
    }

    public class MonthlySalesDto
    {
        public int Month { get; set; }
        public int Count { get; set; }
    }

    public class SalesChartDto
    {
        public List<int> AvailableYears { get; set; } = new();
        public List<CategorySalesDataDto> CategorySalesData { get; set; } = new();
    }

    public class TopTreeUserDto
    {
        public List<UserTopDto> Users { get; set; } = new();
    }

    public class UserTopDto     {
        public int Rank { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal TotalRevenue { get; set; }
    }
}