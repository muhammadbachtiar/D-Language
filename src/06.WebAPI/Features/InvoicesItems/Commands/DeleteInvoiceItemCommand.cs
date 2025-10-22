using MediatR;

namespace MyApp.WebAPI.Features.InvoiceItems.Commands
{
    public record DeleteInvoiceItemCommand(int Id) : IRequest<bool>;
}