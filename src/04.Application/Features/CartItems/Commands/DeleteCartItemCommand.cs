using MediatR;

namespace MyApp.Application.Features.CartItems.Commands
{
    public record DeleteCartItemCommand(int Id) : IRequest<bool>;
}