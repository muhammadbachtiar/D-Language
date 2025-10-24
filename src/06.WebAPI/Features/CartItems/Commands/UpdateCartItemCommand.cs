using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.CartItems.Commands
{
    public record UpdateCartItemCommand(int Id, UpdateCartItemDto CartItemDto) : IRequest<CartItemDto?>;
}