using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Auth.Commands
{
    public record ResendConfirmationEmailCommand(string Email) : IRequest<AuthResponseDto>;
}