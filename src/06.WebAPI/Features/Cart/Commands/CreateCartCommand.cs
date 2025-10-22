using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Cart.Commands
{
    public record CreateCartCommand(CreateCartDto CartDto) : IRequest<CartDto>;
}