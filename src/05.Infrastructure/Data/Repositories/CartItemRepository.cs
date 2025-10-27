using Microsoft.EntityFrameworkCore;
using MyApp.Infrastructure.Data;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Infrastructure.Repositories
{
    public class CartItemRepository : ICartItemRepository
    {
        private readonly DlanguageDbContext _context;

        public CartItemRepository(DlanguageDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CartItem>> GetAllAsync()
        {
            return await _context.CartItems
                .Include(ci => ci.Cart)
                .Include(ci => ci.Course)
                    .ThenInclude(c => c!.Category)
                .Include(ci => ci.Schedule)
                .OrderBy(ci => ci.Id)
                .ToListAsync();
        }

        public async Task<CartItem?> GetByIdAsync(int id)
        {
            return await _context.CartItems.FindAsync(id);
        }

        public async Task<CartItem?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.CartItems
                .Include(ci => ci.Cart)
                .Include(ci => ci.Course)
                    .ThenInclude(c => c!.Category)
                .Include(ci => ci.Schedule)
                .FirstOrDefaultAsync(ci => ci.Id == id);
        }
        public async Task<IEnumerable<CartItem>> GetByCartItemIdsAsync(List<int> cartItemIds, int userId)
        {
            return await _context.CartItems
                .Include(ci => ci.Cart)
                .Include(ci => ci.Course)
                    .ThenInclude(c => c!.Category)
                .Include(ci => ci.Schedule)
                .Where(ci => cartItemIds.Contains(ci.Id) && ci.Cart!.UserId == userId)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.CartItems.AnyAsync(ci => ci.Id == id);
        }

        public async Task<bool> ExistsInCartAsync(int cartId, int courseId, int scheduleId, int? excludeId = null)
        {
            return await _context.CartItems
                .Where(ci => ci.CartId == cartId 
                    && ci.CourseId == courseId 
                    && ci.ScheduleId == scheduleId
                    && (excludeId == null || ci.Id != excludeId))
                .AnyAsync();
        }

        public async Task<bool> IsAlreadyPurchasedAsync(int userId, int courseId, int scheduleId)
        {
            return await _context.MyCourses
                .AnyAsync(mc => mc.UserId == userId 
                    && mc.CourseId == courseId 
                    && mc.ScheduleId == scheduleId);
        }

        public async Task<bool> CartExistsAsync(int cartId)
        {
            return await _context.Carts.AnyAsync(c => c.Id == cartId);
        }

        public async Task<bool> CourseExistsAsync(int courseId)
        {
            return await _context.Courses.AnyAsync(c => c.Id == courseId);
        }

        public async Task<bool> ScheduleExistsAsync(int scheduleId)
        {
            return await _context.Schedules.AnyAsync(s => s.Id == scheduleId);
        }

        public Task<CartItem> CreateAsync(CartItem cartItem)
        {
            _context.CartItems.Add(cartItem);
            return Task.FromResult(cartItem);
        }

        public Task UpdateAsync(CartItem cartItem)
        {
            _context.CartItems.Update(cartItem);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(CartItem cartItem)
        {
            _context.CartItems.Remove(cartItem);
            return Task.CompletedTask;
        }
    }
}