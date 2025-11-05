using FluentValidation;
using MyApp.Application.Features.Schedules.Commands;

namespace MyApp.Application.Features.Schedules.Validators;

public class CreateScheduleCommandValidator : AbstractValidator<CreateScheduleCommand>
{
    public CreateScheduleCommandValidator()
    {
        RuleFor(x => x.CreateScheduleDto.CourseId)
            .NotEmpty()
            .WithMessage("Course ID is required.")
            .GreaterThan(0)
            .WithMessage("Please select a valid course.");

        RuleFor(x => x.CreateScheduleDto.ScheduleAt)
            .NotEmpty()
            .WithMessage("Schedule date and time is required.")
            .GreaterThanOrEqualTo(DateTimeOffset.Now)
            .WithMessage("Schedule date cannot be in the past.");
    }
}