using FluentValidation;
using MyApp.Shared.DTOs;

namespace MyApp.BlazorUI.Validators
{
    public class ResetPasswordModelValidator : AbstractValidator<RequestPasswordResetDto>
    {
        public ResetPasswordModelValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Please enter a valid email address.");
        }
    }
}