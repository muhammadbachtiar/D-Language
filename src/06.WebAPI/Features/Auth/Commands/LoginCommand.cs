using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Auth.Commands
{
    public record LoginCommand(LoginRequestDto Request) : IRequest<AuthResponseDto>;
}