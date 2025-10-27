using MyApp.Domain.Entities;

namespace MyApp.Application.Interfaces.Repositories
{
    public interface IMyCourseRepository
    {
        // Query methods
        Task<IEnumerable<MyCourse>> GetAllAsync();
        Task<MyCourse?> GetByIdAsync(int id);
        Task<MyCourse?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<MyCourse>> GetByUserIdAsync(int userId);
        
        // Validation methods
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsForUserAsync(int userId, int courseId, int scheduleId);
        Task<bool> UserExistsAsync(int userId);
        Task<bool> CourseExistsAsync(int courseId);
        Task<bool> ScheduleExistsAsync(int scheduleId);
        
        // Command methods
        Task<MyCourse> CreateAsync(MyCourse myCourse);
        Task UpdateAsync(MyCourse myCourse);
        Task DeleteAsync(MyCourse myCourse);
    }
}