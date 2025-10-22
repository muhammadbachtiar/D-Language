using MediatR;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Features.Users.Queries
{
    public record GetAllUsersQuery(
        PaginationParameters Parameters,
        string? Role = null,
        string? SearchTerm = null
    ) : IRequest<PagedResponse<IEnumerable<UserDto>>>;
}