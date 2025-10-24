using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Auth.Commands
{
    public record ResetPasswordCommand(ResetPasswordDto Request) : IRequest<AuthResponseDto>;
}