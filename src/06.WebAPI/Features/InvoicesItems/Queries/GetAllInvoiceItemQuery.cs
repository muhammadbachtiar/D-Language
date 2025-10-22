using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.InvoiceItems.Queries
{
    public record GetAllInvoiceItemsQuery() : IRequest<IEnumerable<InvoiceItemDto>>;
}