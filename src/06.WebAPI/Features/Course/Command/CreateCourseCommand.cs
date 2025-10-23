using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Courses.Commands
{
    public record CreateCourseCommand(CreateCourseDto CourseDto) : IRequest<CourseDto>;
}