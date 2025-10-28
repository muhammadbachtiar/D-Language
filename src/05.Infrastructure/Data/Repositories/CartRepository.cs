using Microsoft.EntityFrameworkCore;
using MyApp.Infrastructure.Data;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Infrastructure.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly DlanguageDbContext _context;
        public CartRepository(DlanguageDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Cart>> GetAllAsync()
        {
            return await _context.Carts
                .Include(c => c.User)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Course)
                        .ThenInclude(c => c!.Category)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Schedule)
                .OrderBy(c => c.Id)
                .ToListAsync();
        }

        public async Task<Cart?> GetByIdAsync(int id)
        {
            return await _context.Carts.FindAsync(id);
        }

        public async Task<Cart?> GetByUserIdAsync(int userId)
        {
            return await _context.Carts.FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Cart?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Carts
                .Include(c => c.User)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Course)
                        .ThenInclude(c => c!.Category)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Schedule)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Cart?> GetByUserIdWithDetailsAsync(int userId)
        {
            return await _context.Carts
                .Include(c => c.User)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Course)
                        .ThenInclude(c => c!.Category)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Schedule)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Carts.AnyAsync(c => c.Id == id);
        }

        public async Task<bool> ExistsForUserAsync(int userId)
        {
            return await _context.Carts.AnyAsync(c => c.UserId == userId);
        }

        public Task<Cart> CreateAsync(Cart cart)
        {
            _context.Carts.Add(cart);
            return Task.FromResult(cart);
        }

        public Task UpdateAsync(Cart cart)
        {
            _context.Carts.Update(cart);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Cart cart)
        {
            _context.Carts.Remove(cart);
            return Task.CompletedTask;
        }
    }
}