using FluentValidation;
using MyApp.BlazorUI.Components.Pages.Admin;
using MyApp.Shared.DTOs;

namespace MyApp.Dtos.Validators;

public class EditCourseDialogValidator : AbstractValidator<EditCourseDialog.EditCourseModel>
{
    public EditCourseDialogValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .Length(3, 150).WithMessage("Title must be between 3 and 150 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .Length(10, 2000).WithMessage("Description must be between 10 and 2000 characters.");

        RuleFor(x => x.ImageUrl)
            .NotEmpty().WithMessage("Image URL is required.")
            .When(x => !string.IsNullOrWhiteSpace(x.ImageUrl));

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Price must be greater than or equal to 0.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Please select a valid category.");
    }
}