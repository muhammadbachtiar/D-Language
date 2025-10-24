using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.CartItems.Queries
{
    public record GetAllCartItemsQuery() : IRequest<IEnumerable<CartItemDto>>;
}