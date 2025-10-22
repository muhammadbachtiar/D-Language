using MediatR;

namespace MyApp.WebAPI.Features.Users.Commands
{
    public record DeleteUserCommand(int Id) : IRequest<bool>;
}