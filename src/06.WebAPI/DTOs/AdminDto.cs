namespace MyApp.WebAPI.DTOs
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
    }
}