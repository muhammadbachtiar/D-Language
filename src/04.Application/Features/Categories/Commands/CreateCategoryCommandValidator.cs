using FluentValidation;

namespace MyApp.Application.Features.Categories.Commands;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.CategoryDto.Title)
            .NotEmpty().WithMessage("Title is required.")
            .Length(3, 120).WithMessage("Title must be between 3 and 120 characters.");

        RuleFor(x => x.CategoryDto.Description)
            .NotEmpty().WithMessage("Description is required.")
            .Length(3, 1000).WithMessage("Description must be between 3 and 1000 characters.");

        RuleFor(x => x.CategoryDto.ImageUrl)
            .NotEmpty().WithMessage("Image URL is required.");

        RuleFor(x => x.CategoryDto.ImageHeroUrl)
            .NotEmpty().WithMessage("Hero Image URL is required.");
    }

}