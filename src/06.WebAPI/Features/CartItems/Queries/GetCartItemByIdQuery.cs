using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.CartItems.Queries
{
    public record GetCartItemByIdQuery(int Id) : IRequest<CartItemDto?>;
}