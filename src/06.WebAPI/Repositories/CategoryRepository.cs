using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Repositories.Interfaces;

namespace MyApp.WebAPI.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly DlanguageDbContext _context;

        public CategoryRepository(DlanguageDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync(CategoryFilterParameters? filter = null)
        {
            var query = _context.Categories.AsQueryable();

            if (filter?.IsActive.HasValue == true)
            {
                query = query.Where(c => c.IsActive == filter.IsActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter?.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                query = query.Where(c =>
                    (!string.IsNullOrEmpty(c.Title) && c.Title.ToLower().Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(c.Description) && c.Description.ToLower().Contains(searchTerm)));
            }

            return await query
                .OrderBy(c => c.Id)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        public async Task<Category?> GetByTitleAsync(string title)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c => c.Title.ToLower() == title.ToLower());
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Categories.AnyAsync(c => c.Id == id);
        }

        public async Task<bool> ExistsWithTitleAsync(string title, int? excludeId = null)
        {
            return await _context.Categories
                .Where(c => c.Title.ToLower() == title.ToLower() 
                    && (excludeId == null || c.Id != excludeId))
                .AnyAsync();
        }

        public async Task<Category> CreateAsync(Category category)
        {
            _context.Categories.Add(category);
            return category;
        }

        public async Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
        }

        public async Task DeleteAsync(Category category)
        {
            _context.Categories.Remove(category);
        }
    }
}