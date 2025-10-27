using MyApp.Domain.Entities;

namespace MyApp.Application.Interfaces.Repositories
{
    public interface ICartItemRepository
    {
        // Query methods
        Task<IEnumerable<CartItem>> GetAllAsync();
        Task<CartItem?> GetByIdAsync(int id);
        Task<CartItem?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<CartItem>> GetByCartItemIdsAsync(List<int> cartItemIds, int userId);
        // Validation methods
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsInCartAsync(int cartId, int courseId, int scheduleId, int? excludeId = null);
        Task<bool> IsAlreadyPurchasedAsync(int userId, int courseId, int scheduleId);
        Task<bool> CartExistsAsync(int cartId);
        Task<bool> CourseExistsAsync(int courseId);
        Task<bool> ScheduleExistsAsync(int scheduleId);
        
        // Command methods
        Task<CartItem> CreateAsync(CartItem cartItem);
        Task UpdateAsync(CartItem cartItem);
        Task DeleteAsync(CartItem cartItem);
    }
}