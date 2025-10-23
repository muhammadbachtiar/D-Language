using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.MyCourses.Queries
{
    public record GetMyCoursesByUserIdQuery(int UserId) : IRequest<IEnumerable<MyCourseDto>>;
}