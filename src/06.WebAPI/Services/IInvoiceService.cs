using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Services
{
    public interface IInvoiceService
    {
        Task<IEnumerable<InvoiceDto>> GetAllInvoicesAsync();
        Task<InvoiceDto?> GetInvoiceByIdAsync(int id);
        Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceDto createInvoiceDto);
        Task<bool> DeleteInvoiceAsync(int id);
        Task<bool> InvoiceExistsAsync(int id);
        Task<IEnumerable<InvoiceDto>> GetInvoicesByUserIdAsync(int userId);
        Task<IEnumerable<InvoiceDto>> GetMyInvoicesAsync(int userId);
        Task<InvoiceDto> CheckoutAsync(int userId, int paymentMethodId, List<int> cartItemIds);
    }
}