using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Exceptions;
using MyApp.WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp.WebAPI.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly DlanguageDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<ScheduleService> _logger;

        public ScheduleService(DlanguageDbContext context, IMapper mapper, ILogger<ScheduleService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

       public async Task<IEnumerable<ScheduleDto>> GetAllSchedulesAsync(int? courseId = null)
        {
            var query = _context.Schedules
                .Include(s => s.Course)
                .AsQueryable();

            if (courseId.HasValue)
            {
                query = query.Where(s => s.CourseId == courseId.Value);
            }

            var schedules = await query
                .OrderBy(s => s.Id)
                .ToListAsync();

            if (schedules == null || !schedules.Any())
                throw new NotFoundException("Belum ada jadwal yang ditambahkan");

            return _mapper.Map<IEnumerable<ScheduleDto>>(schedules);
        }

        public async Task<ScheduleDto?> GetScheduleByIdAsync(int id)
        {
            var schedule = await _context.Schedules
                .Include(s => s.Course)
                .Where(s => s.Id == id)
                .FirstOrDefaultAsync();

            if (schedule == null) throw new NotFoundException($"Schedule dengan ID: {id} tidak ditemukan", new { id });

            return schedule != null ? _mapper.Map<ScheduleDto>(schedule) : null;
        }

        public async Task<ScheduleDto> CreateScheduleAsync(CreateScheduleDto createScheduleDto)
        {
            if (!await _context.Courses.AnyAsync(c => c.Id == createScheduleDto.CourseId))
            {
                _logger.LogWarning("Attempt to create schedule with non-existent CourseId: {CourseId}", createScheduleDto.CourseId);
                throw new InvalidOperationException("Course does not exist.");
            }

            var isDuplicate = await _context.Schedules.AnyAsync(s =>
                s.CourseId == createScheduleDto.CourseId &&
                s.ScheduleAt == createScheduleDto.ScheduleAt.UtcDateTime);

            if (isDuplicate)
            {
                _logger.LogWarning("Duplicate schedule detected for CourseId: {CourseId} at {ScheduleAt}",
                    createScheduleDto.CourseId, createScheduleDto.ScheduleAt);
                throw new InvalidOperationException("Schedule with the same CourseId and ScheduleAt already exists.");
            }

            var schedule = _mapper.Map<Schedule>(createScheduleDto);
            schedule.ScheduleAt = createScheduleDto.ScheduleAt.UtcDateTime; // Convert DateTimeOffset to DateTime
            schedule.CreatedAt = DateTime.UtcNow;
            schedule.UpdatedAt = DateTime.UtcNow;

            _context.Schedules.Add(schedule);
            await _context.SaveChangesAsync();

            // Reload schedule with Course for mapping CourseTitle
            var createdSchedule = await _context.Schedules
                .Include(s => s.Course)
                .FirstAsync(s => s.Id == schedule.Id);

            _logger.LogInformation("Schedule created for Course: {CourseTitle} with ID: {ScheduleId} at {ScheduleAt}",
                createdSchedule.Course?.Title, createdSchedule.Id, createdSchedule.ScheduleAt);
            return _mapper.Map<ScheduleDto>(createdSchedule);
        }

        public async Task<ScheduleDto?> UpdateScheduleAsync(int id, UpdateScheduleDto updateScheduleDto)
        {
            var schedule = await _context.Schedules
                .Include(s => s.Course)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (schedule == null)
            {
                _logger.LogWarning("Schedule not found for update: ID {ScheduleId}", id);
                return null;
            }

            _mapper.Map(updateScheduleDto, schedule);
            schedule.ScheduleAt = updateScheduleDto.ScheduleAt.UtcDateTime; // Convert DateTimeOffset to DateTime
            schedule.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Schedule updated for Course: {CourseTitle} with ID: {ScheduleId} at {ScheduleAt}",
                schedule.Course?.Title, schedule.Id, schedule.ScheduleAt);
            return _mapper.Map<ScheduleDto>(schedule);
        }

        public async Task<bool> DeleteScheduleAsync(int id)
        {
            var schedule = await _context.Schedules
                .Include(s => s.Course)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (schedule == null)
            {
                _logger.LogWarning("Schedule not found for deletion: ID {ScheduleId}", id);
                return false;
            }

            // Check for associated InvoiceItems or MyCourses (on_delete: restrict)
            var hasDependencies = await _context.InvoiceItems.AnyAsync(ii => ii.ScheduleId == id) ||
                                 await _context.MyCourses.AnyAsync(mc => mc.ScheduleId == id);
            if (hasDependencies)
            {
                _logger.LogWarning("Attempt to delete schedule with ID: {ScheduleId} which has associated InvoiceItems or MyCourses", id);
                return false;
            }

            // Note: CartItems will cascade delete due to on_delete: cascade
            _context.Schedules.Remove(schedule);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Schedule deleted for Course: {CourseTitle} with ID: {ScheduleId}",
                schedule.Course?.Title, schedule.Id);
            return true;
        }

        public async Task<bool> ScheduleExistsAsync(int id)
        {
            return await _context.Schedules.AnyAsync(s => s.Id == id);
        }
    }
}