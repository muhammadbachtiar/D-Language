using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Users.Commands
{
    public record CreateUserCommand(CreateUserDto UserDto) : IRequest<UserDto>;
}