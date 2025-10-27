using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Invoices.Commands
{
    public record CreateInvoiceCommand(CreateInvoiceDto InvoiceDto) : IRequest<InvoiceDto>;
}