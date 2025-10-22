using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Users.Commands
{
    public record CreateUserAdminCommand(CreateUserAdminDto UserDto) : IRequest<UserDto>;
}