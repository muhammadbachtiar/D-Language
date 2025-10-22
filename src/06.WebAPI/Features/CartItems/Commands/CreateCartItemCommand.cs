using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.CartItems.Commands
{
    public record CreateCartItemCommand(CreateCartItemDto CartItemDto) : IRequest<CartItemDto>;
}