using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Repositories.Interfaces
{
    public interface IScheduleRepository
    {
        // Query methods
        Task<IEnumerable<Schedule>> GetAllAsync(int? courseId = null);
        Task<Schedule?> GetByIdAsync(int id);
        
        // Validation methods
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsWithCourseAndScheduleAtAsync(int courseId, DateTimeOffset scheduleAt);
        Task<bool> HasDependenciesAsync(int id);

        // Command methods
        Task<Schedule> CreateAsync(Schedule schedule);
        Task UpdateAsync(Schedule schedule);
        Task DeleteAsync(Schedule schedule);
    }
}