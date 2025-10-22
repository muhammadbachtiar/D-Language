using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.PaymentMethods.Commands
{
    public record UpdatePaymentMethodCommand(int Id, UpdatePaymentMethodDto PaymentMethodDto) : IRequest<PaymentMethodDto?>;
}