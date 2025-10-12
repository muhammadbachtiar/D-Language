using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Services
{
    public interface ICartService
    {
        Task<IEnumerable<CartDto>> GetAllCartsAsync();
        Task<CartDto?> GetCartByIdAsync(int id);
        Task<CartDto?> GetCartByUserIdAsync(int userId);
        Task<CartDto> CreateCartAsync(CreateCartDto createCartDto);
        Task<CartDto?> UpdateCartAsync(int id, UpdateCartDto updateCartDto);
        Task<bool> DeleteCartAsync(int id);
    }
}