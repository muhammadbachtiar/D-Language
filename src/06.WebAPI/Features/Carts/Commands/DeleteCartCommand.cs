using MediatR;

namespace MyApp.WebAPI.Features.Carts.Commands
{
    public record DeleteCartCommand(int Id) : IRequest<bool>;
}