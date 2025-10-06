using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Services
{
    public interface IInvoiceItemService
    {
        Task<IEnumerable<InvoiceItemDto>> GetAllInvoiceItemsAsync();
        Task<InvoiceItemDto?> GetInvoiceItemByIdAsync(int id);
        Task<IEnumerable<InvoiceItemDto>> GetInvoiceItemsByInvoiceIdAsync(int invoiceId);
        Task<InvoiceItemDto> CreateInvoiceItemAsync(int invoiceId, CreateInvoiceItemDto createInvoiceItemDto);
        Task<bool> DeleteInvoiceItemAsync(int id);
        Task<bool> InvoiceItemExistsAsync(int id);
    }
}