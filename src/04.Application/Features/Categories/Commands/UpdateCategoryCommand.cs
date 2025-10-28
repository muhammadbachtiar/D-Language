using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Categories.Commands
{
    public record UpdateCategoryCommand(int Id, UpdateCategoryDto CategoryDto) : IRequest<CategoryDto?>;
}