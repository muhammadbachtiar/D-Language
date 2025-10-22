using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Cart.Queries
{
    public record GetAllCartsQuery() : IRequest<IEnumerable<CartDto>>;
}