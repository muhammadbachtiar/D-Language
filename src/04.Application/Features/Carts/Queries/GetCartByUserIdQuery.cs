using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Carts.Queries
{
    public record GetCartByUserIdQuery(int UserId) : IRequest<CartDto?>;
}