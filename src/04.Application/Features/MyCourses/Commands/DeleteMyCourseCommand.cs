using MediatR;

namespace MyApp.Application.Features.MyCourses.Commands
{
    public record DeleteMyCourseCommand(int Id) : IRequest<bool>;
}