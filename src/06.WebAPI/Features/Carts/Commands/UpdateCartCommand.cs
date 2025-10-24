using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Carts.Commands
{
    public record UpdateCartCommand(int Id, UpdateCartDto CartDto) : IRequest<CartDto?>;
}