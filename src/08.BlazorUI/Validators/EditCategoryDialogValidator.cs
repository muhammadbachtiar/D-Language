using FluentValidation;
using MyApp.BlazorUI.Components.Pages.Admin;
using MyApp.Shared.DTOs;

namespace MyApp.Dtos.Validators;

public class EditCategoryDialogValidator : AbstractValidator<CategoryDto>
{
    public EditCategoryDialogValidator()
   {
        RuleFor(x => x.Title)
            .Length(3, 120)
            .WithMessage("Title must be between 3 and 120 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Title));

        RuleFor(x => x.Description)
            .Length(3, 1000)
            .WithMessage("Description must be between 3 and 1000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.ImageUrl)
            .NotEmpty()
            .WithMessage("Image URL is required.");

        RuleFor(x => x.ImageHeroUrl)
            .NotEmpty()
            .WithMessage("Hero Image URL is required.");
    }
}