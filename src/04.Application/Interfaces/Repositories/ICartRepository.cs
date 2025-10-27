using MyApp.Domain.Entities;

namespace MyApp.Application.Interfaces.Repositories
{
    public interface ICartRepository
    {
        Task<IEnumerable<Cart>> GetAllAsync();
        Task<Cart?> GetByIdAsync(int id);
        Task<Cart?> GetByUserIdAsync(int userId);
        Task<Cart?> GetByIdWithDetailsAsync(int id);
        Task<Cart?> GetByUserIdWithDetailsAsync(int userId);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsForUserAsync(int userId);
        Task<Cart> CreateAsync(Cart cart);
        Task UpdateAsync(Cart cart);
        Task DeleteAsync(Cart cart);
    }
}