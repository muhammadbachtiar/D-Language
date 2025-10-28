using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Invoices.Commands
{
    public record CheckoutCommand(int UserId, int PaymentMethodId, List<int> CartItemIds) : IRequest<InvoiceDto>;
}