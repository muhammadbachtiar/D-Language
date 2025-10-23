using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using MediatR; 

namespace MyApp.WebAPI.Features.Categories.Queries
{
    public record GetAllCategoriesQuery(CategoryFilterParameters? Filter = null) : IRequest<IEnumerable<CategoryDto>>;
}