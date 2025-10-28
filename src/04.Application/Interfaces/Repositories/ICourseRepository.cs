using MyApp.Base;
using MyApp.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApp.Application.Interfaces.Repositories
{
    public interface ICourseRepository
    {
        // Mengambil semua course, termasuk data Kategori-nya
        Task<IEnumerable<Course>> GetAllCoursesAsync(CourseFilterParameters? filter = null);

        // Mengambil semua course berdasarkan Kategori, termasuk data Kategori-nya
        Task<IEnumerable<Course>> GetAllByCategoryIdAsync(int categoryId);
        
        // Mengambil satu course (data mentah) berdasarkan ID
        Task<Course?> GetCourseByIdAsync(int id);

        // Mengambil satu course berdasarkan ID, termasuk data Kategori-nya
        // Task<Course?> GetByIdWithDetailsAsync(int id);

        // Memeriksa apakah course dengan ID tertentu ada
        Task<bool> ExistsAsync(int id);
        
        Task<bool> HasCoursesAsync(int categoryId);
        
        // Menandai course baru untuk dibuat
        Task<Course> CreateCourseAsync(Course course);
        
        // Menandai course untuk di-update
        Task UpdateAsync(Course course);

        // Menandai course untuk dihapus
        Task DeleteAsync(Course course);

        // course untuk di restore
        Task RestoreAsync(Course course);
    }
}