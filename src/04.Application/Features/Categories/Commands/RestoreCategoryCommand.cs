using MediatR;

namespace MyApp.Application.Features.Categories.Commands
{
    public record RestoreCategoryCommand(int Id) : IRequest<bool>;
}