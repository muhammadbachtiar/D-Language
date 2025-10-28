using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Users.Commands
{
    public record UpdateUserCommand(int Id, UpdateUserDto UserDto,int ActorId) : IRequest<UserDto?>;
}