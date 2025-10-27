using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.CartItems.Commands
{
    public record UpdateCartItemCommand(int Id, UpdateCartItemDto CartItemDto) : IRequest<CartItemDto?>;
}