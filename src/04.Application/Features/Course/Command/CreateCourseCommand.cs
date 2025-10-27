using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Courses.Commands
{
    public record CreateCourseCommand(CreateCourseDto CourseDto) : IRequest<CourseDto>;
}