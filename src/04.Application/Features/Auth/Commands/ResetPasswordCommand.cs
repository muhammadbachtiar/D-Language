using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Auth.Commands
{
    public record ResetPasswordCommand(ResetPasswordDto Request) : IRequest<AuthResponseDto>;
}