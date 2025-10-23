using MediatR;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Features.Courses.Queries
{
    public record GetAllCoursesQuery(CourseFilterParameters? Filter) : IRequest<IEnumerable<CourseDto>>;
}