using MediatR;

namespace MyApp.WebAPI.Features.Courses.Commands
{
    public record DeleteCourseCommand(int Id) : IRequest<bool>;
}