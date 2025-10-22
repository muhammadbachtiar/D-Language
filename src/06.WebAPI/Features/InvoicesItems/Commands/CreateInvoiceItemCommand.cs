using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.InvoiceItems.Commands
{
    public record CreateInvoiceItemCommand(int InvoiceId, CreateInvoiceItemDto InvoiceItemDto) : IRequest<InvoiceItemDto>;
}