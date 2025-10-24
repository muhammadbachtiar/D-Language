using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.InvoiceItems.Queries
{
    public record GetInvoiceItemsByInvoiceIdQuery(int InvoiceId) : IRequest<IEnumerable<InvoiceItemDto>>;
}