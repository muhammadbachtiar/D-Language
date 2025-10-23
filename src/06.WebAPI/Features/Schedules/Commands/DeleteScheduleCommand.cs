using MediatR;

namespace MyApp.WebAPI.Features.Schedules.Commands
{
    public record DeleteScheduleCommand(int Id) : IRequest<bool>;
}