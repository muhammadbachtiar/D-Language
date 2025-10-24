using MediatR;

namespace MyApp.WebAPI.Features.Invoices.Commands
{
    public record DeleteInvoiceCommand(int Id) : IRequest<bool>;
}