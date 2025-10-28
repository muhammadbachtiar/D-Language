using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.CartItems.Commands
{
    public record CreateCartItemCommand(CreateCartItemDto CartItemDto) : IRequest<CartItemDto>;
}