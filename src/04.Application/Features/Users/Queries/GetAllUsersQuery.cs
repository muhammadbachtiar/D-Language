using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base;

namespace MyApp.Application.Features.Users.Queries
{
    public record GetAllUsersQuery(
        PaginationParameters Parameters,
        string? Role = null,
        string? SearchTerm = null
    ) : IRequest<PagedResponse<IEnumerable<UserDto>>>;
}