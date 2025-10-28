using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;

namespace MyApp.Client.ApiClients.Interfaces;
public interface ICategoryApiClient
{
    Task<ApiResponse<IEnumerable<CategoryDto>>?> GetAllCategorysAsync(CategoryFilterParameters? filter = null);
    Task<ApiResponse<CategoryDto>?> GetCategoryByIdAsync(int id);
    Task<ApiResponse<CategoryDto>?> CreateCategoryAsync(CreateCategoryDto createDto);
    Task<ApiResponse<CategoryDto>?> UpdateCategoryAsync(int id, UpdateCategoryDto updateDto);
    Task<bool> RestoreCategoryAsync(int id);
    Task<bool> DeleteCategoryAsync(int id);
}