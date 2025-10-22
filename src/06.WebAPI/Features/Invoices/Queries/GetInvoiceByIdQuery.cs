using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Invoices.Queries
{
    public record GetInvoiceByIdQuery(int Id) : IRequest<InvoiceDto?>;
}