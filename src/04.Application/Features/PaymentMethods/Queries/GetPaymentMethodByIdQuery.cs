using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.PaymentMethods.Queries
{
    public record GetPaymentMethodByIdQuery(int Id) : IRequest<PaymentMethodDto?>;
}