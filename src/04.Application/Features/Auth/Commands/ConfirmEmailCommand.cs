using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Auth.Commands
{
    public record ConfirmEmailCommand(int UserId, string Token) : IRequest<AuthResponseDto>;
}