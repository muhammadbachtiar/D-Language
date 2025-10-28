using MediatR;

namespace MyApp.Application.Features.Carts.Commands
{
    public record DeleteCartCommand(int Id) : IRequest<bool>;
}