using Microsoft.EntityFrameworkCore;
using MyApp.Infrastructure.Data;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Infrastructure.Repositories
{
    public class MyCourseRepository : IMyCourseRepository
    {
        private readonly DlanguageDbContext _context;

        public MyCourseRepository(DlanguageDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MyCourse>> GetAllAsync()
        {
            return await _context.MyCourses
                .Include(mc => mc.User)
                .Include(mc => mc.Course)
                    .ThenInclude(c => c!.Category)
                .Include(mc => mc.Schedule)
                .OrderBy(mc => mc.Id)
                .ToListAsync();
        }

        public async Task<MyCourse?> GetByIdAsync(int id)
        {
            return await _context.MyCourses.FindAsync(id);
        }

        public async Task<MyCourse?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.MyCourses
                .Include(mc => mc.User)
                .Include(mc => mc.Course)
                    .ThenInclude(c => c!.Category)
                .Include(mc => mc.Schedule)
                .FirstOrDefaultAsync(mc => mc.Id == id);
        }

        public async Task<IEnumerable<MyCourse>> GetByUserIdAsync(int userId)
        {
            return await _context.MyCourses
                .Include(mc => mc.User)
                .Include(mc => mc.Course)
                    .ThenInclude(c => c!.Category)
                .Include(mc => mc.Schedule)
                .Where(mc => mc.UserId == userId)
                .OrderBy(mc => mc.Schedule!.ScheduleAt)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.MyCourses.AnyAsync(mc => mc.Id == id);
        }

        public async Task<bool> ExistsForUserAsync(int userId, int courseId, int scheduleId)
        {
            return await _context.MyCourses
                .AnyAsync(mc => mc.UserId == userId 
                    && mc.CourseId == courseId 
                    && mc.ScheduleId == scheduleId);
        }

        public async Task<bool> UserExistsAsync(int userId)
        {
            return await _context.Users.AnyAsync(u => u.Id == userId);
        }

        public async Task<bool> CourseExistsAsync(int courseId)
        {
            return await _context.Courses.AnyAsync(c => c.Id == courseId);
        }

        public async Task<bool> ScheduleExistsAsync(int scheduleId)
        {
            return await _context.Schedules.AnyAsync(s => s.Id == scheduleId);
        }

        public Task<MyCourse> CreateAsync(MyCourse myCourse)
        {
            _context.MyCourses.Add(myCourse);
            return Task.FromResult(myCourse);
        }

        public Task UpdateAsync(MyCourse myCourse)
        {
            _context.MyCourses.Update(myCourse);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(MyCourse myCourse)
        {
            _context.MyCourses.Remove(myCourse);
            return Task.CompletedTask;
        }
    }
}