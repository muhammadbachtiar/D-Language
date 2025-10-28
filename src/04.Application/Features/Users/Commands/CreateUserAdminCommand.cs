using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Users.Commands
{
    public record CreateUserAdminCommand(CreateUserAdminDto UserDto) : IRequest<UserDto>;
}