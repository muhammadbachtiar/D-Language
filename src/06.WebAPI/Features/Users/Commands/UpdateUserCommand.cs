using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Users.Commands
{
    public record UpdateUserCommand(int Id, UpdateUserDto UserDto,int ActorId) : IRequest<UserDto?>;
}