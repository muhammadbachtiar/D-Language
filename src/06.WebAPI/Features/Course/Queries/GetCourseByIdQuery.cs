using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Courses.Queries
{
    public record GetCourseByIdQuery(int Id) : IRequest<CourseDto?>;
}