using AutoMapper;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using Microsoft.EntityFrameworkCore;
using AutoMapper.QueryableExtensions;
using MyApp.WebAPI.Exceptions;

namespace MyApp.WebAPI.Services
{
    public class MyCourseService : IMyCourseService
    {
        private readonly DlanguageDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<MyCourseService> _logger;

        public MyCourseService(DlanguageDbContext context, IMapper mapper, ILogger<MyCourseService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<MyCourseDto>> GetAllMyCoursesAsync()
        {
            return await _context.MyCourses
                .AsNoTracking()
                .Include(mc => mc.Course)
                    .ThenInclude(c => c!.Category)
                .Include(mc => mc.Schedule)
                .OrderBy(c => c.Id)
                .ProjectTo<MyCourseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<MyCourseDto?> GetMyCourseByIdAsync(int id)
        {
            var item = await _context.MyCourses
                .AsNoTracking()
                .Include(mc => mc.Course)
                    .ThenInclude(c => c!.Category)
                .Include(mc => mc.Schedule)
                .Where(c => c.Id == id)
                .ProjectTo<MyCourseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (item == null) throw new NotFoundException($"MyCourse dengan ID: {id} tidak ditemukan", new { id });

            return item;
        }
        public async Task<IEnumerable<MyCourseDto>> GetMyCoursesByUserIdAsync(int userId)
        {
            var myCourses = await _context.MyCourses
                .Include(mc => mc.User)
                .Include(mc => mc.Course)
                    .ThenInclude(c => c!.Category)
                .Include(mc => mc.Schedule)
                .Where(mc => mc.UserId == userId)
                .OrderBy(mc => mc.Schedule!.ScheduleAt)
                .ToListAsync();

            _logger.LogInformation("Retrieved {Count} courses for User: {UserId}", myCourses.Count, userId);

            return _mapper.Map<IEnumerable<MyCourseDto>>(myCourses);
        }

        public async Task<MyCourseDto> CreateMyCourseAsync(CreateMyCourseDto createMyCourseDto)
        {
            var myCourse = _mapper.Map<MyCourse>(createMyCourseDto);
            _context.MyCourses.Add(myCourse);
            await _context.SaveChangesAsync();

            await _context.Entry(myCourse)
                .Reference(mc => mc.Course)
                .LoadAsync();

            if (myCourse.Course != null)
            {
                await _context.Entry(myCourse.Course)
                    .Reference(c => c.Category)
                    .LoadAsync();
            }

            await _context.Entry(myCourse)
                .Reference(mc => mc.Schedule)
                .LoadAsync();

            _logger.LogInformation("MyCourse created for Course: {CourseName} with ID: {MyCourseId}",
                myCourse.Course?.Title ?? "Unknown", myCourse.Id);

            return _mapper.Map<MyCourseDto>(myCourse);
        }

        public async Task<MyCourseDto?> UpdateMyCourseAsync(int id, UpdateMyCourseDto updateCourseDto)
        {
            var myCourse = await _context.MyCourses.FindAsync(id);
            if (myCourse == null)
            {
                return null;
            }

            _mapper.Map(updateCourseDto, myCourse);
            myCourse.UpdatedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Course updated: {CourseName} with ID: {CourseId}",
                myCourse.Course?.Title, myCourse.Id);

            return _mapper.Map<MyCourseDto>(myCourse);
        }

        public async Task<bool> DeleteMyCourseAsync(int id)
        {
            var myCourse = await _context.MyCourses.FindAsync(id);
            if (myCourse == null)
            {
                return false;
            }

            _context.MyCourses.Remove(myCourse);
            await _context.SaveChangesAsync();

            _logger.LogInformation("MyCourse deleted with ID: {MyCourseId}", id);

            return true;
        }
        
        public async Task<bool> MyCourseExistsAsync(int id)
        {
            return await _context.MyCourses.AnyAsync(c => c.Id == id);
        }
    }
}
