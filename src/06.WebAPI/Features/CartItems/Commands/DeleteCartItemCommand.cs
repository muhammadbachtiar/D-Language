using MediatR;

namespace MyApp.WebAPI.Features.CartItems.Commands
{
    public record DeleteCartItemCommand(int Id) : IRequest<bool>;
}