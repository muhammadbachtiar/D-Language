using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Courses.Queries
{
    public record GetCourseByIdQuery(int Id) : IRequest<CourseDto?>;
}