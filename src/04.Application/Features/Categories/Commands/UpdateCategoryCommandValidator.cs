using FluentValidation;

namespace MyApp.Application.Features.Categories.Commands;

public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.CategoryDto.Title)
            .Length(3, 120).WithMessage("Title must be between 3 and 120 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.CategoryDto.Title));

        RuleFor(x => x.CategoryDto.Description)
            .Length(3, 1000).WithMessage("Description must be between 3 and 1000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.CategoryDto.Description));

        RuleFor(x => x.CategoryDto.ImageUrl)
            .NotEmpty().WithMessage("Image URL is required.");

        RuleFor(x => x.CategoryDto.ImageHeroUrl)
            .NotEmpty().WithMessage("Hero Image URL is required.");
    }

}