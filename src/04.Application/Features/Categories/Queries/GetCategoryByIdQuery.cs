using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Categories.Queries
{
    public record GetCategoryByIdQuery(int Id) : IRequest<CategoryDto?>;
}