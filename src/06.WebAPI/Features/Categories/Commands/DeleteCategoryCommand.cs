using MediatR;

namespace MyApp.WebAPI.Features.Categories.Commands
{
    public record DeleteCategoryCommand(int Id) : IRequest<bool>;
}