using MyApp.Base;
using MyApp.Domain.Entities;

namespace MyApp.Application.Interfaces.Repositories
{
    public interface IInvoiceRepository
    {
        // Query methods
        Task<(IEnumerable<Invoice> Invoices, int TotalCount)> GetAllAsync(
            PaginationParameters parameters, 
            string? searchTerm = null);
        Task<Invoice?> GetByIdAsync(int id);
        Task<Invoice?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<Invoice>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Invoice>> GetMyInvoicesAsync(int userId);
        
        // Validation methods
        Task<bool> ExistsAsync(int id);
        
        // Command methods
        Task<Invoice> CreateAsync(Invoice invoice);
        Task UpdateAsync(Invoice invoice);
        Task DeleteAsync(Invoice invoice);
    }
}