using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Invoices.Queries
{
    public record GetInvoicesByUserIdQuery(int UserId) : IRequest<IEnumerable<InvoiceDto>>;
}