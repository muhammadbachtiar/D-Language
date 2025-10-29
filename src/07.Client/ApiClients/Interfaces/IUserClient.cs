using MyApp.Base;
using MyApp.Shared.DTOs;
namespace MyApp.Client.ApiClients.Interfaces;
public interface IUserApiClient
{
    Task<PagedResponse<IEnumerable<UserDto>>?> GetAllUsersAsync(int pageNumber = 1, int pageSize = 10, string? role = null, string? searchTerm = null);
    Task<ApiResponse<UserDto>?> GetUserByIdAsync(int id);
    Task<ApiResponse<UserDto>?> CreateUserAdminAsync(CreateUserAdminDto createUserAdminDto);
    Task<ApiResponse<UserDto>?> UpdateUserAsync(int id, UpdateUserDto updateUserDto);
    Task<bool> DeleteUserAsync(int id);
}