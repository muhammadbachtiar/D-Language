using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Categories.Commands
{
    public record CreateCategoryCommand(CreateCategoryDto CategoryDto) : IRequest<CategoryDto>;
}