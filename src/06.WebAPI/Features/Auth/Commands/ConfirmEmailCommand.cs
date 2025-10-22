using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Auth.Commands
{
    public record ConfirmEmailCommand(int UserId, string Token) : IRequest<AuthResponseDto>;
}