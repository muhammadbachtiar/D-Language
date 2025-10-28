using MyApp.Domain.Entities;

namespace MyApp.Application.Interfaces.Repositories
{
    public interface IInvoiceItemRepository
    {
        // Query methods
        Task<IEnumerable<InvoiceItem>> GetAllAsync();
        Task<InvoiceItem?> GetByIdAsync(int id);
        Task<InvoiceItem?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<InvoiceItem>> GetByInvoiceIdAsync(int invoiceId);
        
        // Validation methods
        Task<bool> ExistsAsync(int id);
        Task<bool> InvoiceExistsAsync(int invoiceId);
        Task<bool> CourseExistsAsync(int courseId);
        Task<bool> ScheduleExistsAsync(int scheduleId);
        
        // Command methods
        Task<InvoiceItem> CreateAsync(InvoiceItem invoiceItem);
        Task DeleteAsync(InvoiceItem invoiceItem);
    }
}