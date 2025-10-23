using MediatR;

namespace MyApp.WebAPI.Features.Courses.Commands
{
    public record RestoreCourseCommand(int Id) : IRequest<bool>;
}