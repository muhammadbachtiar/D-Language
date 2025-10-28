using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.InvoiceItems.Queries
{
    public record GetInvoiceItemByIdQuery(int Id) : IRequest<InvoiceItemDto?>;
}