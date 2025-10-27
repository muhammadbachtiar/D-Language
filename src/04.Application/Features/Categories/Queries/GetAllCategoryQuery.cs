using MyApp.Shared.DTOs;
using MyApp.Base;
using MediatR; 

namespace MyApp.Application.Features.Categories.Queries
{
    public record GetAllCategoriesQuery(CategoryFilterParameters? Filter = null) : IRequest<IEnumerable<CategoryDto>>;
}