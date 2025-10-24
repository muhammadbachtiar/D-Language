using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Schedules.Queries
{
    public record GetScheduleByIdQuery(int Id) : IRequest<ScheduleDto?>;
}