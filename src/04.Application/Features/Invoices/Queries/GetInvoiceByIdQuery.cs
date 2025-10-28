using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Invoices.Queries
{
    public record GetInvoiceByIdQuery(int Id) : IRequest<InvoiceDto?>;
}