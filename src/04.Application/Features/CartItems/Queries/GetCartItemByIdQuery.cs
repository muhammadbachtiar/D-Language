using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.CartItems.Queries
{
    public record GetCartItemByIdQuery(int Id) : IRequest<CartItemDto?>;
}