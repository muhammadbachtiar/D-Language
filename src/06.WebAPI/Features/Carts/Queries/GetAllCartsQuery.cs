using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Carts.Queries
{
    public record GetAllCartsQuery() : IRequest<IEnumerable<CartDto>>;
}