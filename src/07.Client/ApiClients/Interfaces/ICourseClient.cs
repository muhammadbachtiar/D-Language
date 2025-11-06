using MyApp.Base;
using MyApp.Shared.DTOs;

namespace MyApp.Client.ApiClients.Interfaces;
public interface ICourseApiClient
{
    Task<ApiResponse<IEnumerable<CourseDto>>?> GetAllCoursesAsync(CourseFilterParameters? filter = null);
    Task<ApiResponse<CourseDto>?> GetCourseByIdAsync(int id);
    Task<ApiResponse<CourseDto>?> CreateCourseAsync(CreateCourseDto createDto);
    Task<ApiResponse<CourseDto>?> UpdateCourseAsync(int id, UpdateCourseDto updateDto);
    Task<ApiResponse<List<CourseDto>>> GetCoursesByCategoryAsync(int categoryId);

    Task<bool> RestoreCourseAsync(int id);
    Task<bool> DeleteCourseAsync(int id);
}