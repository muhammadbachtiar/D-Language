using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Users.Queries
{
    public record GetUserByIdQuery(int Id) : IRequest<UserDto?>;
}