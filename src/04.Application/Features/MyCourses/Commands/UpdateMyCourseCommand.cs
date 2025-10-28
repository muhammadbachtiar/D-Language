using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.MyCourses.Commands
{
    public record UpdateMyCourseCommand(int Id, UpdateMyCourseDto MyCourseDto) : IRequest<MyCourseDto?>;
}