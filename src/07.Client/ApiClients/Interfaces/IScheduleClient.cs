using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;

namespace MyApp.Client.ApiClients.Interfaces;
public interface IScheduleApiClient
{
    Task<ApiResponse<IEnumerable<ScheduleDto>>?> GetAllSchedulesAsync(int? courseId);
    Task<ApiResponse<ScheduleDto>?> GetScheduleByIdAsync(int id);
    Task<ApiResponse<ScheduleDto>?> CreateScheduleAsync(CreateScheduleDto createDto);
    Task<ApiResponse<ScheduleDto>?> UpdateScheduleAsync(int id, UpdateScheduleDto updateDto);
    Task<bool> DeleteScheduleAsync(int id);
}
