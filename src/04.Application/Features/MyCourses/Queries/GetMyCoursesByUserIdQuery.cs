using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.MyCourses.Queries
{
    public record GetMyCoursesByUserIdQuery(int UserId) : IRequest<IEnumerable<MyCourseDto>>;
}