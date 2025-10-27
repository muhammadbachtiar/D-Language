using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.InvoiceItems.Commands
{
    public record CreateInvoiceItemCommand(int InvoiceId, CreateInvoiceItemDto InvoiceItemDto) : IRequest<InvoiceItemDto>;
}