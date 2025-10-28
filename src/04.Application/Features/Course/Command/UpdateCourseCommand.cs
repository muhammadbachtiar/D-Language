using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Courses.Commands
{
    public record UpdateCourseCommand(int Id, UpdateCourseDto CourseDto) : IRequest<CourseDto?>;
}