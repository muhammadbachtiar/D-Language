using MediatR;

namespace MyApp.Application.Features.Auth.Commands
{
    public record LogoutCommand(int UserId) : IRequest<bool>;
}