using MediatR;
using MyApp.Base;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Invoices.Queries
{
    public record GetAllInvoicesQuery(
        PaginationParameters Parameters,
        string? SearchTerm = null
    ) : IRequest<PagedResponse<IEnumerable<InvoiceDto>>>;
}