using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace MyApp.WebAPI.Services
{
    public interface IUserService
    {
        Task<PagedResponse<IEnumerable<UserDto>>> GetAllUsersAsync(PaginationParameters parameters, string? role = null, string? searchTerm = null);
        Task<UserDto?> GetUserByIdAsync(int id);
        Task<UserDto> CreateUserAsync(CreateUserDto createUserDto);
        Task<UserDto> CreateUserAdminAsync(CreateUserAdminDto createUserAdminDto);
        Task<UserDto?> UpdateUserAsync(int id, UpdateUserDto updateUserDto);
        Task<bool> DeleteUserAsync(int id);
        Task<bool> UserExistsAsync(int id);
        Task<bool> EmailExistsAsync(string email, int? excludeUserId = null);
        Task<bool> CanDeactivateAdminAsync(int adminId);
    }
}