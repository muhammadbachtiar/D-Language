using MediatR; 

using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Schedules.Queries
{
    public record GetAllSchedulesQuery(int? CourseId = null) : IRequest<IEnumerable<ScheduleDto>>;
}