using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Auth.Commands
{
    public record RequestPasswordResetCommand(RequestPasswordResetDto Request) : IRequest<AuthResponseDto>;
}