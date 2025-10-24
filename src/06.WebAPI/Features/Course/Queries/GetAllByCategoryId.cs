using MediatR;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models; // sesuaikan namespace entity Course

namespace MyApp.WebAPI.Features.Courses.Queries
{
    public record GetAllByCategoryIdQuery(int CategoryId) : IRequest<List<CourseDto>>;
}