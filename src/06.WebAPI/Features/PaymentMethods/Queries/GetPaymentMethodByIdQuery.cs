using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.PaymentMethods.Queries
{
    public record GetPaymentMethodByIdQuery(int Id) : IRequest<PaymentMethodDto?>;
}