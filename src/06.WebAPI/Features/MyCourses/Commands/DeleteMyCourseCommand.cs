using MediatR;

namespace MyApp.WebAPI.Features.MyCourses.Commands
{
    public record DeleteMyCourseCommand(int Id) : IRequest<bool>;
}