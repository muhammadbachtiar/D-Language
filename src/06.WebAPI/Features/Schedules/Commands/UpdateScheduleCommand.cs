using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Schedules.Commands
{
    public record UpdateScheduleCommand(int Id, UpdateScheduleDto UpdateScheduleDto) : IRequest<ScheduleDto?>;
}