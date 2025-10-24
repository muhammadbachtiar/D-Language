using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Invoices.Commands
{
    public record CheckoutCommand(int UserId, int PaymentMethodId, List<int> CartItemIds) : IRequest<InvoiceDto>;
}