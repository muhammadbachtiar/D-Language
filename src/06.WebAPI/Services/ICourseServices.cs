using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Services
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseDto>> GetAllCoursesAsync(CourseFilterParameters? filter = null);
        Task<CourseDto?> GetCourseByIdAsync(int id);
        Task<CourseDto> CreateCourseAsync(CreateCourseDto createCourseDto);
        Task<CourseDto?> UpdateCourseAsync(int id, UpdateCourseDto updateCourseDto);
        
        Task<bool> RestoreCourseAsync(int id);
        Task<bool> DeleteCourseAsync(int id);
    }
}