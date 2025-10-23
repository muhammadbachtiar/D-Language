using MediatR; 

using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Schedules.Queries
{
    public record GetAllSchedulesQuery(int? CourseId = null) : IRequest<IEnumerable<ScheduleDto>>;
}