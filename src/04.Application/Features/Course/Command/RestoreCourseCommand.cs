using MediatR;

namespace MyApp.Application.Features.Courses.Commands
{
    public record RestoreCourseCommand(int Id) : IRequest<bool>;
}