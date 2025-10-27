using MyApp.Base;
using MyApp.Domain.Entities;

namespace MyApp.Application.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync(CategoryFilterParameters? filter = null);
        Task<Category?> GetByIdAsync(int id);
        Task<Category?> GetByTitleAsync(string title);
        
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsWithTitleAsync(string title, int? excludeId = null);
        
        Task<Category> CreateAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(Category category);
    }
}