using MediatR;

namespace MyApp.Application.Features.Schedules.Commands
{
    public record DeleteScheduleCommand(int Id) : IRequest<bool>;
}