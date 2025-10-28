using MediatR;

namespace MyApp.Application.Features.InvoiceItems.Commands
{
    public record DeleteInvoiceItemCommand(int Id) : IRequest<bool>;
}