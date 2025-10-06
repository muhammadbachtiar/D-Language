using MyApp.WebAPI.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApp.WebAPI.Services
{
    public interface ICartItemService
    {
        Task<IEnumerable<CartItemDto>> GetAllCartItemsAsync();
        Task<CartItemDto?> GetCartItemByIdAsync(int id);
        Task<CartItemDto> CreateCartItemAsync(CreateCartItemDto createCartItemDto);
        Task<CartItemDto?> UpdateCartItemAsync(int id, UpdateCartItemDto updateCartItemDto);
        Task<bool> DeleteCartItemAsync(int id);
        Task<bool> CartItemExistsAsync(int id);
    }
}