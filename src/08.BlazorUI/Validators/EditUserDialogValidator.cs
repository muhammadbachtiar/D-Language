using FluentValidation;
using MyApp.BlazorUI.Components.Pages.Admin;

namespace MyApp.BlazorUI.Validators;

public class EditUserDialogValidator : AbstractValidator<EditUserDialog.EditUserModel>
{
    public EditUserDialogValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MinimumLength(3).WithMessage("Name must be at least 3 characters")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters")
            .Matches(@"^[a-zA-Z\s]+$").WithMessage("Name can only contain letters and spaces");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MaximumLength(100).WithMessage("Email cannot exceed 100 characters");

        // Password optional, but if entered, it must meet the criteria
        When(x => !string.IsNullOrWhiteSpace(x.Password), () =>
        {
            RuleFor(x => x.Password)
                .MinimumLength(8).WithMessage("Password must be at least 8 characters")
                .MaximumLength(100).WithMessage("Password cannot exceed 100 characters")
                .Matches(@"^(?=.*[a-z])").WithMessage("Password must contain at least one lowercase letter")
                .Matches(@"^(?=.*[A-Z])").WithMessage("Password must contain at least one uppercase letter")
                .Matches(@"^(?=.*\d)").WithMessage("Password must contain at least one digit")
                .Matches(@"^(?=.*[@$!%*?&#])").WithMessage("Password must contain at least one special character (@$!%*?&#)");
        });
    }
}