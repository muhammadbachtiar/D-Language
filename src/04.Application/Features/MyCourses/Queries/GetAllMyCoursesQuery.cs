using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.MyCourses.Queries
{
    public record GetAllMyCoursesQuery() : IRequest<IEnumerable<MyCourseDto>>;
}