using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Repositories.Interfaces;


namespace MyApp.WebAPI.Repositories
{
    public class ScheduleRepository : IScheduleRepository
    {
        private readonly DlanguageDbContext _context;

        public ScheduleRepository(DlanguageDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Schedule>> GetAllAsync(int? courseId = null)
        {
            var query = _context.Schedules
                .Include(s => s.Course)
                .AsQueryable();

            if (courseId.HasValue)
            {
                query = query.Where(s => s.CourseId == courseId.Value);
            }

            return await query
                .OrderBy(s => s.Id)
                .ToListAsync();
        }

        public async Task<Schedule?> GetByIdAsync(int id)
        {
            return await _context.Schedules
                .Include(s => s.Course)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Schedules.AnyAsync(s => s.Id == id);
        }

        public async Task<bool> ExistsWithCourseAndScheduleAtAsync(int courseId, DateTimeOffset scheduleAt)
        {
            return await _context.Schedules.AnyAsync(s =>
                s.CourseId == courseId &&
                s.ScheduleAt == scheduleAt);
        }

        public async Task<bool> HasDependenciesAsync(int id)
        {
            return await _context.InvoiceItems.AnyAsync(ii => ii.ScheduleId == id) ||
                   await _context.MyCourses.AnyAsync(mc => mc.ScheduleId == id);
        }

        public async Task<Schedule> CreateAsync(Schedule schedule)
        {
            _context.Schedules.Add(schedule);
            return schedule;
        }

        public async Task UpdateAsync(Schedule schedule)
        {
            _context.Schedules.Update(schedule);
        }

        public async Task DeleteAsync(Schedule schedule)
        {
            _context.Schedules.Remove(schedule);
        }
    }
}