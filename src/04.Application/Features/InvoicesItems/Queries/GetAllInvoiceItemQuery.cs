using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.InvoiceItems.Queries
{
    public record GetAllInvoiceItemsQuery() : IRequest<IEnumerable<InvoiceItemDto>>;
}