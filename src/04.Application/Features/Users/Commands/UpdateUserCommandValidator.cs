using FluentValidation;
using MyApp.Application.Features.Users.Commands;

namespace MyApp.Application.Features.Users.Validators;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        // --- Name ---
        RuleFor(x => x.UserDto.Name)
            .NotEmpty().WithMessage("Name is required")
            .MinimumLength(3).WithMessage("Name must be at least 3 characters long")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters")
            .Matches(@"^[a-zA-Z\s]+$").WithMessage("Name can only contain letters and spaces");

        // --- Email ---
        RuleFor(x => x.UserDto.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MaximumLength(255).WithMessage("Email cannot exceed 255 characters");

        // --- Password (optional, tapi jika diisi harus valid) ---
        When(x => !string.IsNullOrWhiteSpace(x.UserDto.Password), () =>
        {
            RuleFor(x => x.UserDto.Password)
                .MinimumLength(8).WithMessage("Password must be at least 8 characters long")
                .MaximumLength(255).WithMessage("Password cannot exceed 255 characters")
                .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter")
                .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter")
                .Matches(@"\d").WithMessage("Password must contain at least one number")
                .Matches(@"[@$!%*?&#]").WithMessage("Password must contain at least one special character (@$!%*?&#)");
        });

        // --- ID ---
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid user ID");

        // --- ActorId ---
        RuleFor(x => x.ActorId)
            .GreaterThan(0).WithMessage("Invalid actor ID");
    }
}
