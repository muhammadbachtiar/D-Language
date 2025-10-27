using Microsoft.EntityFrameworkCore;
using MyApp.Infrastructure.Data;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using MyApp.Base;

namespace MyApp.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DlanguageDbContext _context;

        public UserRepository(DlanguageDbContext context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<User> Users, int TotalCount)> GetAllAsync(
            PaginationParameters parameters, 
            string? role = null, 
            string? searchTerm = null)
        {
            var query = _context.Users.AsQueryable();
            
            // Filter by role if provided
            if (!string.IsNullOrEmpty(role))
            {
                if (Enum.TryParse<UserRole>(role, true, out var userRole))
                {
                    query = query.Where(u => u.Role == userRole);
                }
            }
            
            // Search by name or email
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(u => 
                    EF.Functions.Like(u.Name, $"%{searchTerm}%") || 
                    (u.Email != null && EF.Functions.Like(u.Email, $"%{searchTerm}%"))
                );
            }
            
            var totalCount = await query.CountAsync();
            
            var users = await query
                .OrderBy(u => u.Id)
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();
            
            return (users, totalCount);
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByRefreshTokenAsync(string refreshToken)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Users.AnyAsync(u => u.Id == id);
        }

        public async Task<bool> ExistsWithEmailAsync(string email, int? excludeUserId = null)
        {
            return await _context.Users
                .Where(u => u.Email == email && (excludeUserId == null || u.Id != excludeUserId))
                .AnyAsync();
        }

        public async Task<bool> CanDeactivateAdminAsync(int adminId)
        {
            var activeAdminCount = await _context.Users
                .Where(u => u.Role == UserRole.Admin && u.IsActive && u.Id != adminId)
                .CountAsync();
            
            return activeAdminCount > 0;
        }

        public async Task<bool> HasInvoicesAsync(int userId)
        {
            return await _context.Invoices.AnyAsync(i => i.UserId == userId);
        }

        public Task<User> CreateAsync(User user)
        {
            _context.Users.Add(user);
            return Task.FromResult(user);
        }

        public Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(User user)
        {
            _context.Users.Remove(user);
            return Task.CompletedTask;
        }
    }
}