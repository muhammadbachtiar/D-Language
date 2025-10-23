using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Courses.Commands
{
    public record UpdateCourseCommand(int Id, UpdateCourseDto CourseDto) : IRequest<CourseDto?>;
}