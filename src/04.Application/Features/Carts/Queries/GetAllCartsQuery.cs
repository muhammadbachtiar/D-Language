using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Carts.Queries
{
    public record GetAllCartsQuery() : IRequest<IEnumerable<CartDto>>;
}