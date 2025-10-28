using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.CartItems.Queries
{
    public record GetAllCartItemsQuery() : IRequest<IEnumerable<CartItemDto>>;
}