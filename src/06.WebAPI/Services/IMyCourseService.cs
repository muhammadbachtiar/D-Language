using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Services
{
    public interface IMyCourseService
    {
        Task<IEnumerable<MyCourseDto>> GetAllMyCoursesAsync();
        Task<MyCourseDto?> GetMyCourseByIdAsync(int id);
        Task<MyCourseDto> CreateMyCourseAsync(CreateMyCourseDto createCourseDto);
        Task<MyCourseDto?> UpdateMyCourseAsync(int id, UpdateMyCourseDto updateCourseDto);
        Task<bool> DeleteMyCourseAsync(int id);
    }
}