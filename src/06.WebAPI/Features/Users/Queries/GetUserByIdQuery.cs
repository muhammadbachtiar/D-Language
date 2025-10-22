using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Users.Queries
{
    public record GetUserByIdQuery(int Id) : IRequest<UserDto?>;
}