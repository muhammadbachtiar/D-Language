using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Auth.Commands
{
    public record RegisterCommand(RegisterRequestDto Request) : IRequest<AuthResponseDto>;
}