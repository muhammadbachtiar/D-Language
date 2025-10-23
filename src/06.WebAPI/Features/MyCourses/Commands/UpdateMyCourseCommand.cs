using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.MyCourses.Commands
{
    public record UpdateMyCourseCommand(int Id, UpdateMyCourseDto MyCourseDto) : IRequest<MyCourseDto?>;
}