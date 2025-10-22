using MediatR;

namespace MyApp.WebAPI.Features.Cart.Commands
{
    public record DeleteCartCommand(int Id) : IRequest<bool>;
}