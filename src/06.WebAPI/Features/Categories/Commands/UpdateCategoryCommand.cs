using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Categories.Commands
{
    public record UpdateCategoryCommand(int Id, UpdateCategoryDto CategoryDto) : IRequest<CategoryDto?>;
}