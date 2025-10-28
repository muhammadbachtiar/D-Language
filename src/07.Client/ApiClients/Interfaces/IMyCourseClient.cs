using MyApp.Base;
using MyApp.Shared.DTOs;

namespace MyApp.Client.ApiClients.Interfaces;
public interface IMyCourseClient
{
    Task<ApiResponse<IEnumerable<MyCourseDto>>?> GetMyCoursesAsync();
}