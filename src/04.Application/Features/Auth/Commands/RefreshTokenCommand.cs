using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Auth.Commands
{
    public record RefreshTokenCommand(RefreshTokenRequestDto Request) : IRequest<AuthResponseDto>;
}