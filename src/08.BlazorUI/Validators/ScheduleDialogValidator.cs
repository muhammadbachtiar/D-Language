using FluentValidation;
using MyApp.BlazorUI.Components.Pages.Admin;

namespace MyApp.Dtos.Validators;

public class ScheduleDialogValidator : AbstractValidator<ScheduleDialog.ScheduleModel>
{
    public ScheduleDialogValidator()
    {
        RuleFor(x => x.ScheduleAt)
            .NotNull()
            .WithMessage("Schedule date is required.")
            .Must(BeValidFutureDate)
            .WithMessage("Schedule date cannot be in the past.")
            .WithName("ScheduleAt");

        RuleFor(x => x.ScheduleTime)
            .NotNull()
            .WithMessage("Schedule time is required.")
            .Must(BeValidFutureTime)
            .WithMessage("Schedule time cannot be in the past")
            .WithName("ScheduleTime");
    }

    private bool BeValidFutureDate(DateTime? date)
    {
        if (!date.HasValue) return true; 
        return date.Value.Date >= DateTimeOffset.Now.Date;
    }

    private bool BeValidFutureTime(ScheduleDialog.ScheduleModel model, TimeSpan? time)
    {
        if (!model.ScheduleAt.HasValue || !time.HasValue) return true;

        var combined = model.ScheduleAt.Value.Date + time.Value;
        var scheduleAt = new DateTimeOffset(combined, TimeSpan.FromHours(7)); 
        return scheduleAt >= DateTimeOffset.Now;
    }
}