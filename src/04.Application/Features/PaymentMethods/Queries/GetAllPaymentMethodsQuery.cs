using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.PaymentMethods.Queries
{
    public record GetAllPaymentMethodsQuery() : IRequest<IEnumerable<PaymentMethodDto>>;
}