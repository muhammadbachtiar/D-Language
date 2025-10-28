using MediatR;

namespace MyApp.Application.Features.Courses.Commands
{
    public record DeleteCourseCommand(int Id) : IRequest<bool>;
}