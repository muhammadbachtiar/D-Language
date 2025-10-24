using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.MyCourses.Commands
{
    public record CreateMyCourseCommand(CreateMyCourseDto MyCourseDto) : IRequest<MyCourseDto>;
}