using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.InvoiceItems.Queries
{
    public record GetInvoiceItemsByInvoiceIdQuery(int InvoiceId) : IRequest<IEnumerable<InvoiceItemDto>>;
}