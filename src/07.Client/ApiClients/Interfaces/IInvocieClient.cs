
using MyApp.Base;
using MyApp.Shared.DTOs;

namespace MyApp.Client.ApiClients.Interfaces;
public interface IInvoiceClient
{
    Task<PagedResponse<IEnumerable<InvoiceDto>>?> GetAllInvoicesAsync(
        int pageNumber,
        int pageSize,
        string? searchTerm);
    Task<ApiResponse<IEnumerable<InvoiceDto>>?> GetMyInvoicesAsync();
    Task<ApiResponse<InvoiceDto>?> GetInvoiceByIdAsync(int id);
}