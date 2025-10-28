using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Auth.Commands
{
    public record ResendConfirmationEmailCommand(string Email) : IRequest<AuthResponseDto>;
}