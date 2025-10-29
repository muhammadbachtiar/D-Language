using Microsoft.EntityFrameworkCore;
using MyApp.Infrastructure.Data;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using MyApp.Base;

namespace MyApp.Infrastructure.Repositories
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
                #pragma warning disable CA1862
                var searchTerm = filter.SearchTerm.ToLower();
                query = query.Where(c =>
                    (!string.IsNullOrEmpty(c.Title) && c.Title.ToLower().Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(c.Description) && c.Description.ToLower().Contains(searchTerm)));
                #pragma warning restore CA1862 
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
                .FirstOrDefaultAsync(c => c.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Categories.AnyAsync(c => c.Id == id);
        }

        public async Task<bool> ExistsWithTitleAsync(string title, int? excludeId = null)
        {
            return await _context.Categories
                .Where(c => c.Title.Equals(title, StringComparison.OrdinalIgnoreCase) 
                    && (excludeId == null || c.Id != excludeId))
                .AnyAsync();
        }

        public Task<Category> CreateAsync(Category category)
        {
            _context.Categories.Add(category);
            return Task.FromResult(category);
        }

        public Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Category category)
        {
            _context.Categories.Remove(category);
            return Task.CompletedTask;
        }
    }
}