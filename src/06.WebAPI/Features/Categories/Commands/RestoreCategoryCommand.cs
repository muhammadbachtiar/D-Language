using MediatR;
namespace MyApp.WebAPI.Features.Categories.Commands
{
    public record RestoreCategoryCommand(int Id) : IRequest<bool>;
}