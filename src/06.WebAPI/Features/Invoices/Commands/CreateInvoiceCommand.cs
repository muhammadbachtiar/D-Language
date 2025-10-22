using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Invoices.Commands
{
    public record CreateInvoiceCommand(CreateInvoiceDto InvoiceDto) : IRequest<InvoiceDto>;
}