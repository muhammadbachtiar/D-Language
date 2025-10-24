using MediatR;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Invoices.Queries
{
    public record GetAllInvoicesQuery(
        PaginationParameters Parameters,
        string? SearchTerm = null
    ) : IRequest<PagedResponse<IEnumerable<InvoiceDto>>>;
}