using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base;

namespace MyApp.Application.Features.Courses.Queries
{
    public record GetAllCoursesQuery(CourseFilterParameters? Filter) : IRequest<IEnumerable<CourseDto>>;
}