using FluentValidation;
using MyApp.Application.Features.Schedules.Commands;

namespace MyApp.Application.Features.Schedules.Validators;

public class UpdateScheduleCommandValidator : AbstractValidator<UpdateScheduleCommand>
{
    public UpdateScheduleCommandValidator()
    {
        RuleFor(x => x.UpdateScheduleDto.CourseId)
            .NotEmpty()
            .WithMessage("Course ID is required.")
            .GreaterThan(0)
            .WithMessage("Please select a valid course.")
            .When(x => x.UpdateScheduleDto != null);

        RuleFor(x => x.UpdateScheduleDto.ScheduleAt)
            .NotEmpty()
            .WithMessage("Schedule date and time is required.")
            .GreaterThanOrEqualTo(DateTimeOffset.Now)
            .WithMessage("Schedule date cannot be in the past.")
            .When(x => x.UpdateScheduleDto != null);
    }
}