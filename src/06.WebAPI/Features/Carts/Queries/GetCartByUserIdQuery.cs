using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Carts.Queries
{
    public record GetCartByUserIdQuery(int UserId) : IRequest<CartDto?>;
}