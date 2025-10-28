using MediatR;

namespace MyApp.Application.Features.Users.Commands
{
    public record DeleteUserCommand(int Id) : IRequest<bool>;
}