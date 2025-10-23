using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.MyCourses.Queries
{
    public record GetMyCourseByIdQuery(int Id) : IRequest<MyCourseDto?>;
}