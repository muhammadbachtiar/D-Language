using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Categories.Queries
{
    public record GetCategoryByIdQuery(int Id) : IRequest<CategoryDto?>;
}