using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Exceptions;
using MyApp.WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp.WebAPI.Services
{
    public class CartItemService : ICartItemService
    {
        private readonly DlanguageDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CartItemService> _logger;

        public CartItemService(DlanguageDbContext context, IMapper mapper, ILogger<CartItemService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<CartItemDto>> GetAllCartItemsAsync()
        {
            var cartItems = await _context.CartItems
                .Include(ci => ci.Course)
                .Include(ci => ci.Schedule)
                .OrderBy(ci => ci.Id)
                .ToListAsync();

            if (cartItems == null || !cartItems.Any()) throw new NotFoundException($"Keranjang masih kosong");

            return _mapper.Map<IEnumerable<CartItemDto>>(cartItems);
        }

        public async Task<CartItemDto?> GetCartItemByIdAsync(int id)
        {
            var cartItem = await _context.CartItems
                .Include(ci => ci.Course)
                .Include(ci => ci.Schedule)
                .Where(ci => ci.Id == id)
                .FirstOrDefaultAsync();

            if (cartItem == null) throw new NotFoundException($"Keranjang item dengan ID:{id} tidak ditemukan", new { CartItemId = id });

            return cartItem != null ? _mapper.Map<CartItemDto>(cartItem) : null;
        }

        public async Task<CartItemDto> CreateCartItemAsync(CreateCartItemDto createCartItemDto)
        {
            // 1. Validate CartId exists
            var cart = await _context.Carts
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == createCartItemDto.CartId);
            
            if (cart == null)
            {
                _logger.LogWarning("Cart not found: {CartId}", createCartItemDto.CartId);
                throw new InvalidOperationException("Cart does not exist.");
            }

            // 2. Validate CourseId exists
            if (!await _context.Courses.AnyAsync(c => c.Id == createCartItemDto.CourseId))
            {
                _logger.LogWarning("Course not found: {CourseId}", createCartItemDto.CourseId);
                throw new InvalidOperationException("Course does not exist.");
            }

            // 3. Validate ScheduleId exists
            if (!await _context.Schedules.AnyAsync(s => s.Id == createCartItemDto.ScheduleId))
            {
                _logger.LogWarning("Schedule not found: {ScheduleId}", createCartItemDto.ScheduleId);
                throw new InvalidOperationException("Schedule does not exist.");
            }

            // 4. Apakah kombinasi course+schedule sudah ada di cart?
            var existingInCart = await _context.CartItems
                .AnyAsync(ci => ci.CartId == createCartItemDto.CartId 
                    && ci.CourseId == createCartItemDto.CourseId 
                    && ci.ScheduleId == createCartItemDto.ScheduleId);
            
            if (existingInCart)
            {
                _logger.LogWarning("Course+Schedule already in cart: CartId {CartId}, CourseId {CourseId}, ScheduleId {ScheduleId}",
                    createCartItemDto.CartId, createCartItemDto.CourseId, createCartItemDto.ScheduleId);
                throw new InvalidOperationException("This course with selected schedule is already in your cart.");
            }

            // 5. CEK: Apakah kombinasi course+schedule ada di MyCourse?
            var alreadyPurchased = await _context.MyCourses
                .AnyAsync(mc => mc.UserId == cart.UserId 
                    && mc.CourseId == createCartItemDto.CourseId 
                    && mc.ScheduleId == createCartItemDto.ScheduleId);
            
            if (alreadyPurchased)
            {
                _logger.LogWarning("Course+Schedule already purchased: UserId {UserId}, CourseId {CourseId}, ScheduleId {ScheduleId}",
                    cart.UserId, createCartItemDto.CourseId, createCartItemDto.ScheduleId);
                throw new InvalidOperationException("You have already purchased this course with this schedule.");
            }

            // 6. Jika lolos semua validasi, buat CartItem baru
            var cartItem = _mapper.Map<CartItem>(createCartItemDto);
            cartItem.CreatedAt = DateTimeOffset.UtcNow;
            cartItem.UpdatedAt = DateTimeOffset.UtcNow;

            _context.CartItems.Add(cartItem);
            
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("IX_CartItem_Cart_Course_Schedule") == true)
            {
                _logger.LogError(ex, "Duplicate cart item detected");
                throw new InvalidOperationException("This course with selected schedule is already in your cart.");
            }

            // 7. Load relasi untuk response
            var createdCartItem = await _context.CartItems
                .Include(ci => ci.Course)
                .Include(ci => ci.Schedule)
                .FirstAsync(ci => ci.Id == cartItem.Id);

            _logger.LogInformation("Cart item created: Cart {CartId}, Course {CourseTitle}, Schedule {ScheduleAt}, ID {CartItemId}",
                createdCartItem.CartId, createdCartItem.Course?.Title, createdCartItem.Schedule?.ScheduleAt, createdCartItem.Id);
            
            return _mapper.Map<CartItemDto>(createdCartItem);
        }

        public async Task<CartItemDto?> UpdateCartItemAsync(int id, UpdateCartItemDto updateCartItemDto)
        {
            var cartItem = await _context.CartItems
                .Include(ci => ci.Course)
                .Include(ci => ci.Schedule)
                .FirstOrDefaultAsync(ci => ci.Id == id);
            if (cartItem == null)
            {
                _logger.LogWarning("Cart item not found for update: ID {CartItemId}", id);
                return null;
            }

            // Validate CartId, CourseId, and ScheduleId
            if (!await _context.Carts.AnyAsync(c => c.Id == updateCartItemDto.CartId))
            {
                _logger.LogWarning("Attempt to update cart item with non-existent CartId: {CartId}", updateCartItemDto.CartId);
                throw new InvalidOperationException("Cart does not exist.");
            }

            if (!await _context.Courses.AnyAsync(c => c.Id == updateCartItemDto.CourseId))
            {
                _logger.LogWarning("Attempt to update cart item with non-existent CourseId: {CourseId}", updateCartItemDto.CourseId);
                throw new InvalidOperationException("Course does not exist.");
            }

            if (!await _context.Schedules.AnyAsync(s => s.Id == updateCartItemDto.ScheduleId))
            {
                _logger.LogWarning("Attempt to update cart item with non-existent ScheduleId: {ScheduleId}", updateCartItemDto.ScheduleId);
                throw new InvalidOperationException("Schedule does not exist.");
            }

            if (await _context.CartItems.AnyAsync(ci => ci.CartId == updateCartItemDto.CartId &&
                                                       ci.CourseId == updateCartItemDto.CourseId &&
                                                       ci.ScheduleId == updateCartItemDto.ScheduleId &&
                                                       ci.Id != id))
            {
                _logger.LogWarning("Attempt to update cart item to duplicate for CartId: {CartId}, CourseId: {CourseId}, ScheduleId: {ScheduleId}",
                    updateCartItemDto.CartId, updateCartItemDto.CourseId, updateCartItemDto.ScheduleId);
                throw new InvalidOperationException("Cart already contains this course and schedule.");
            }

            _mapper.Map(updateCartItemDto, cartItem);
            cartItem.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Cart item updated for Cart: {CartId}, Course: {CourseTitle}, Schedule: {ScheduleAt}, ID: {CartItemId}",
                cartItem.CartId, cartItem.Course?.Title, cartItem.Schedule?.ScheduleAt, cartItem.Id);
            return _mapper.Map<CartItemDto>(cartItem);
        }

        public async Task<bool> DeleteCartItemAsync(int id)
        {
            var cartItem = await _context.CartItems
                .Include(ci => ci.Course)
                .Include(ci => ci.Schedule)
                .FirstOrDefaultAsync(ci => ci.Id == id);
            if (cartItem == null)
            {
                _logger.LogWarning("Cart item not found for deletion: ID {CartItemId}", id);
                return false;
            }

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Cart item deleted for Cart: {CartId}, Course: {CourseTitle}, Schedule: {ScheduleAt}, ID: {CartItemId}",
                cartItem.CartId, cartItem.Course?.Title, cartItem.Schedule?.ScheduleAt, cartItem.Id);
            return true;
        }

        public async Task<bool> CartItemExistsAsync(int id)
        {
            return await _context.CartItems.AnyAsync(ci => ci.Id == id);
        }
    }
}