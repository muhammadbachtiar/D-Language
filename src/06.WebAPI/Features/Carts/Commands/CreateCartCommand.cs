using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Carts.Commands
{
    public record CreateCartCommand(CreateCartDto CartDto) : IRequest<CartDto>;
}