using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Domain.Entities;

namespace MyApp.Application.Features.Courses.Queries
{
    public record GetAllByCategoryIdQuery(int CategoryId) : IRequest<List<CourseDto>>;
}