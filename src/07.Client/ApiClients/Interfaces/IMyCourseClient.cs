using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;

namespace MyApp.Client.ApiClients.Interfaces;
public interface IMyCourseClient
{
    Task<ApiResponse<IEnumerable<MyCourseDto>>?> GetMyCoursesAsync();
}