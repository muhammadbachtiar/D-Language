using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Schedules.Queries
{
    public record GetScheduleByIdQuery(int Id) : IRequest<ScheduleDto?>;
}