using MyApp.Base;
using MyApp.Domain.Entities;

namespace MyApp.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        // Query methods
        Task<(IEnumerable<User> Users, int TotalCount)> GetAllAsync(
            PaginationParameters parameters, 
            string? role = null, 
            string? searchTerm = null);
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByRefreshTokenAsync(string refreshToken);
        
        // Validation methods
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsWithEmailAsync(string email, int? excludeUserId = null);
        Task<bool> CanDeactivateAdminAsync(int adminId);
        Task<bool> HasInvoicesAsync(int userId);
        
        // Command methods
        Task<User> CreateAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(User user);
    }
}