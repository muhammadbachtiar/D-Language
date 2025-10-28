using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Schedules.Commands
{
    public record CreateScheduleCommand(CreateScheduleDto CreateScheduleDto) : IRequest<ScheduleDto>;
}