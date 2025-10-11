using AutoMapper;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using Microsoft.EntityFrameworkCore;
using AutoMapper.QueryableExtensions;
using SQLitePCL;
using MyApp.WebAPI.Exceptions;

namespace MyApp.WebAPI.Services
{
    public class CartService : ICartService
    {
        private readonly DlanguageDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CartService> _logger;

        public CartService(DlanguageDbContext context, IMapper mapper, ILogger<CartService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<CartDto>> GetAllCartsAsync()
        {
            var carts = await _context.Carts
                .Include(c => c.User)
                .Select(c => new CartDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    UserName = c.User != null ? c.User.Name : null
                })
                .OrderBy(c => c.Id)
                .ToListAsync();

            if (carts == null || !carts.Any()) throw new NotFoundException($"Belum ada item yang ditambahkan");

            return _mapper.Map<IEnumerable<CartDto>>(carts);
        }

        public async Task<CartDto?> GetCartByIdAsync(int id)
        {
            var cart = await _context.Carts
                .Include(c => c.User)
                .Select(c => new CartDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    UserName = c.User != null ? c.User.Name : null
                })
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();

            if (cart == null) throw new NotFoundException($"Keranjang dengan ID:{id} tidak ditemukan", new { CartId = id });

            return cart != null ? _mapper.Map<CartDto>(cart) : null;
        }

        public async Task<CartDto> CreateCartAsync(CreateCartDto createCartDto)
        {
            var cart = _mapper.Map<Cart>(createCartDto);
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Cart created: with ID: {CartId}", cart.Id);
            return _mapper.Map<CartDto>(cart);
        }

        public async Task<CartDto?> UpdateCartAsync(int id, UpdateCartDto updateCartDto)
        {
            var cart = await _context.Carts.FindAsync(id);
            if (cart == null)
            {
                return null;
            }

            _mapper.Map(updateCartDto, cart);
            cart.UpdatedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Cart updated: with ID: {CartId}", cart.Id);

            return _mapper.Map<CartDto>(cart);
        }

        public async Task<bool> DeleteCartAsync(int id)
        {
            var cart = await _context.Carts.FindAsync(id);
            if (cart == null)
            {
                return false;
            }

            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Cart deleted: with ID: {CartId}", cart.Id);

            return true;
        }
        
        public async Task<bool> CartExistsAsync(int id)
        {
            return await _context.Carts.AnyAsync(c => c.Id == id);
        }
    }
}