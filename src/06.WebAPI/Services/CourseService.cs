using AutoMapper;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using Microsoft.EntityFrameworkCore;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Http.HttpResults;
using MyApp.WebAPI.Exceptions;

namespace MyApp.WebAPI.Services
{
    public class CourseService : ICourseService
    {
        private readonly DlanguageDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CourseService> _logger;

        public CourseService(DlanguageDbContext context, IMapper mapper, ILogger<CourseService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<CourseDto>> GetAllCoursesAsync(CourseFilterParameters? filter = null)
        {
            var query = _context.Courses
                .AsNoTracking()
                .Include(c => c.Category) // Eagerly load the Category navigation property
                .OrderBy(c => c.Id)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    ImageUrl = c.ImageUrl,
                    Price = c.Price,
                    CategoryId = c.CategoryId,
                    IsActive = c.IsActive,
                    CategoryTitle = c.Category != null ? c.Category.Title : null // Safe null handling
                });

            // Filter berdasarkan IsActive jika disediakan
            if (filter?.IsActive.HasValue == true)
            {
                query = query.Where(c => c.IsActive == filter.IsActive.Value);
            }

            // Filter berdasarkan SearchTerm jika disediakan
            if (!string.IsNullOrWhiteSpace(filter?.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                query = query.Where(c =>
                    (!string.IsNullOrEmpty(c.Title) && c.Title.ToLower().Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(c.Description) && c.Description.ToLower().Contains(searchTerm))
                );
            }

            var courses = await query.ToListAsync();

            if (courses == null || !courses.Any())
            {
                throw new NotFoundException("Belum ada kelas yang ditambahkan");
            }

            return courses;
        }

        public async Task<CourseDto?> GetCourseByIdAsync(int id)
        {
            var course = await _context.Courses
                .Where(c => c.Id == id)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    ImageUrl = c.ImageUrl,
                    Price = c.Price,
                    CategoryId = c.CategoryId,
                    CategoryTitle = c.Category != null ? c.Category.Title : null
                })
                .FirstOrDefaultAsync();

            if (course == null) throw new NotFoundException($"Kelas dengan ID:{id} tidak ditemukan", new { courseId = id });

            return course != null ? _mapper.Map<CourseDto>(course) : null;
        }

        public async Task<CourseDto> CreateCourseAsync(CreateCourseDto createCourseDto)
        {
            var course = _mapper.Map<Course>(createCourseDto);
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Course created: {CourseName} with ID: {CourseId}",
                course.Title, course.Id);
            return _mapper.Map<CourseDto>(course);
        }

        public async Task<CourseDto?> UpdateCourseAsync(int id, UpdateCourseDto updateCourseDto)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return null;
            }

            _mapper.Map(updateCourseDto, course);
            course.UpdatedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Course updated: {CourseName} with ID: {CourseId}",
                course.Title, course.Id);

            return _mapper.Map<CourseDto>(course);
        }

        public async Task<bool> RestoreCourseAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return false;
            }

            if (course.IsActive)
            {
                throw new InvalidOperationException("Cannot restore an already active course");
            }
            course.IsActive = true;
            course.UpdatedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Course restored: {CourseName} with ID: {CourseId}",
                course.Title, course.Id);

            return true;
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return false;
            }

            if (!course.IsActive)
            {
                throw new InvalidOperationException("Cannot delete an already inactive course");
            }

            course.IsActive = false;
            course.UpdatedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Course soft deleted: {CourseName} with ID: {CourseId}",
                course.Title, course.Id);

            return true;
        }

        public async Task<bool> CourseExistsAsync(int id)
        {
            return await _context.Courses.AnyAsync(c => c.Id == id);
        }

    }
}
