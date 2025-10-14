using MyApp.WebAPI.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApp.WebAPI.Services
{
    public interface IScheduleService
    {
        Task<IEnumerable<ScheduleDto>> GetAllSchedulesAsync(int? courseId);
        Task<ScheduleDto?> GetScheduleByIdAsync(int id);
        Task<ScheduleDto> CreateScheduleAsync(CreateScheduleDto createScheduleDto);
        Task<ScheduleDto?> UpdateScheduleAsync(int id, UpdateScheduleDto updateScheduleDto);
        Task<bool> DeleteScheduleAsync(int id);
        Task<bool> ScheduleExistsAsync(int id);
    }
}