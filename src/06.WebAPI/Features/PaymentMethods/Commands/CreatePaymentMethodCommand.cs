using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.PaymentMethods.Commands
{
    public record CreatePaymentMethodCommand(CreatePaymentMethodDto PaymentMethodDto) : IRequest<PaymentMethodDto>;
}