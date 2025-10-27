using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.MyCourses.Commands
{
    public record CreateMyCourseCommand(CreateMyCourseDto MyCourseDto) : IRequest<MyCourseDto>;
}