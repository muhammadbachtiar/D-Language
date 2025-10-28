using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Categories.Commands
{
    public record CreateCategoryCommand(CreateCategoryDto CategoryDto) : IRequest<CategoryDto>;
}