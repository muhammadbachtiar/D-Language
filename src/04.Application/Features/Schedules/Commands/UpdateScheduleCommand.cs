using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Schedules.Commands
{
    public record UpdateScheduleCommand(int Id, UpdateScheduleDto UpdateScheduleDto) : IRequest<ScheduleDto?>;
}