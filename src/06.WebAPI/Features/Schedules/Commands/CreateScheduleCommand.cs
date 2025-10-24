using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Schedules.Commands
{
    public record CreateScheduleCommand(CreateScheduleDto CreateScheduleDto) : IRequest<ScheduleDto>;
}