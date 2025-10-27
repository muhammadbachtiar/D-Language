using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Carts.Commands
{
    public record CreateCartCommand(CreateCartDto CartDto) : IRequest<CartDto>;
}