using MediatR;

namespace MyApp.WebAPI.Features.PaymentMethods.Commands
{
    public record DeletePaymentMethodCommand(int Id) : IRequest<bool>;
}