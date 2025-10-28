using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Carts.Commands
{
    public record UpdateCartCommand(int Id, UpdateCartDto CartDto) : IRequest<CartDto?>;
}