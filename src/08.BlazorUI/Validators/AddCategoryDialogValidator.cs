using FluentValidation;
using MyApp.BlazorUI.Components.Pages.Admin;

namespace MyApp.Dtos.Validators;

public class AddCategoryDialogValidator : AbstractValidator<AddCategoryDialog.AddCategoryModel>
{

    public AddCategoryDialogValidator()
   {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .Length(3, 120)
            .WithMessage("Title must be between 3 and 120 characters.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required.")
            .Length(3, 1000)
            .WithMessage("Description must be between 3 and 1000 characters.");

        RuleFor(x => x.ImageUrl)
            .NotEmpty()
            .WithMessage("Image URL is required.");

        RuleFor(x => x.ImageHeroUrl)
            .NotEmpty()
            .WithMessage("Hero Image URL is required.");
    }

}