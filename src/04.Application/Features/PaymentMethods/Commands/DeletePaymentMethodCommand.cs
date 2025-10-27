using MediatR;

namespace MyApp.Application.Features.PaymentMethods.Commands
{
    public record DeletePaymentMethodCommand(int Id) : IRequest<bool>;
}