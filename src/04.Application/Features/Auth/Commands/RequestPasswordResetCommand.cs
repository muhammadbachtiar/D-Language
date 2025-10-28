using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Auth.Commands
{
    public record RequestPasswordResetCommand(RequestPasswordResetDto Request) : IRequest<AuthResponseDto>;
}