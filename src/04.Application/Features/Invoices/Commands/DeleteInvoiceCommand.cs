using MediatR;

namespace MyApp.Application.Features.Invoices.Commands
{
    public record DeleteInvoiceCommand(int Id) : IRequest<bool>;
}