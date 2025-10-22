using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.InvoiceItems.Queries
{
    public record GetInvoiceItemByIdQuery(int Id) : IRequest<InvoiceItemDto?>;
}