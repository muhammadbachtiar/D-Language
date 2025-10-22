using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Auth.Commands
{
    public record RefreshTokenCommand(RefreshTokenRequestDto Request) : IRequest<AuthResponseDto>;
}