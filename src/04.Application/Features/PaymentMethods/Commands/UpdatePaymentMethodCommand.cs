using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.PaymentMethods.Commands
{
    public record UpdatePaymentMethodCommand(int Id, UpdatePaymentMethodDto PaymentMethodDto) : IRequest<PaymentMethodDto?>;
}