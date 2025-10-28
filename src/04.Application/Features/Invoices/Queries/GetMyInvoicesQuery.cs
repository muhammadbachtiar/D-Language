using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Invoices.Queries
{
    public record GetMyInvoicesQuery(int UserId) : IRequest<IEnumerable<InvoiceDto>>;
}