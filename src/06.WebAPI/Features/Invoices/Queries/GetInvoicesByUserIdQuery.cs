using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Invoices.Queries
{
    public record GetInvoicesByUserIdQuery(int UserId) : IRequest<IEnumerable<InvoiceDto>>;
}