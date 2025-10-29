using Microsoft.EntityFrameworkCore;
using MyApp.Infrastructure.Data;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using MyApp.Base;

namespace MyApp.Infrastructure.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly DlanguageDbContext _context;
        public CourseRepository(DlanguageDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Course>> GetAllCoursesAsync(CourseFilterParameters? filter = null)
        {
            IQueryable<Course> query = BuildBaseQuery();

            query = ApplyFilters(query, filter);
            query = ApplySorting(query, filter);

            return await query.ToListAsync();
        }

        private IQueryable<Course> BuildBaseQuery()
        {
            return _context.Courses
                .AsNoTracking()
                .Include(course => course.Category);
        }

        private static IQueryable<Course> ApplyFilters(IQueryable<Course> query, CourseFilterParameters? filter)
        {
            if (filter == null)
            {
                return query;
            }

            if (!string.IsNullOrEmpty(filter.Title))
                query = query.Where(c => c.Title.Contains(filter.Title));

            if (!string.IsNullOrEmpty(filter.Category))
                query = query.Where(c => c.Category != null && c.Category.Title == filter.Category);

            if (filter.MinPrice.HasValue)
                query = query.Where(c => c.Price >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(c => c.Price <= filter.MaxPrice.Value);

            if (filter.IsActive.HasValue)
                query = query.Where(c => c.IsActive == filter.IsActive.Value);

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var searchTerm = $"%{filter.SearchTerm}%";
                query = query.Where(c =>
                    EF.Functions.Like(c.Title!, searchTerm) ||
                    EF.Functions.Like(c.Description!, searchTerm)
                );
            }

            return query;
        }
        
        private static IQueryable<Course> ApplySorting(IQueryable<Course> query, CourseFilterParameters? filter)
        {
            if (filter != null && !string.IsNullOrEmpty(filter.SortBy))
            {
                query = filter.SortBy.ToLower() switch
                {
                    "title" => filter.SortDescending ? query.OrderByDescending(c => c.Title) : query.OrderBy(c => c.Title),
                    "price" => filter.SortDescending ? query.OrderByDescending(c => c.Price) : query.OrderBy(c => c.Price),
                    "createdat" => filter.SortDescending ? query.OrderByDescending(c => c.CreatedAt) : query.OrderBy(c => c.CreatedAt),
                    _ => query.OrderBy(c => c.Id) 
                };
            }
            else
            {
                query = query.OrderBy(c => c.Id);
            }
            
            return query;
        }

        public async Task<Course?> GetCourseByIdAsync(int id)
        {
            return await _context.Courses
                .Include(course => course.Category)
                .FirstOrDefaultAsync(course => course.Id == id);
        }

        public async Task<IEnumerable<Course>> GetAllByCategoryIdAsync(int categoryId)
        {
            // FindAsync dioptimalkan untuk pencarian via Primary Key
            return await _context.Courses
                .Where(c => c.CategoryId == categoryId)
                .Include(course => course.Category)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            // AnyAsync adalah cara paling efisien untuk cek keberadaan data
            return await _context.Courses.AnyAsync(course => course.Id == id);
        }

        // --- Metode C-U-D ---
        // Metode ini tidak perlu 'async' karena mereka hanya mengubah 
        // status entity di memory. SaveChangesAsync() di UnitOfWork-lah
        // yang sebenarnya melakukan operasi I/O asinkron.

        public async Task<bool> HasCoursesAsync(int categoryId)
            {
                return await _context.Courses
                    .AnyAsync(c => c.CategoryId == categoryId);
            }
        // Create
        public Task<Course> CreateCourseAsync(Course course)
        {
            _context.Courses.Add(course);
            return Task.FromResult(course);
        }

        // Update
        public Task UpdateAsync(Course course)
        {
            _context.Courses.Update(course);
            return Task.CompletedTask;
        }

        // Delete
        public Task DeleteAsync(Course course)
        {
            _context.Courses.Remove(course);
            return Task.CompletedTask;
        }

        // Restore
        public Task RestoreAsync(Course course)
        {
            course.IsActive = true;
            _context.Courses.Update(course);
            return Task.CompletedTask;
        }
    }
}