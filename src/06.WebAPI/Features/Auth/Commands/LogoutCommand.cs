using MediatR;

namespace MyApp.WebAPI.Features.Auth.Commands
{
    public record LogoutCommand(int UserId) : IRequest<bool>;
}