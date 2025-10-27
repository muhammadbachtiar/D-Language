using MediatR;

namespace MyApp.Application.Features.Categories.Commands
{
    public record DeleteCategoryCommand(int Id) : IRequest<bool>;
}