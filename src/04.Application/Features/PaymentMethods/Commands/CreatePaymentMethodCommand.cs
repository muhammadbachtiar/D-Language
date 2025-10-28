using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.PaymentMethods.Commands
{
    public record CreatePaymentMethodCommand(CreatePaymentMethodDto PaymentMethodDto) : IRequest<PaymentMethodDto>;
}