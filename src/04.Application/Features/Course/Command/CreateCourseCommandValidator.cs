using FluentValidation;

namespace MyApp.Application.Features.Courses.Commands;

public class CreateCourseCommandValidator : AbstractValidator<CreateCourseCommand>
{
    public CreateCourseCommandValidator()
    {
        RuleFor(x => x.CourseDto.Title)
            .NotEmpty().WithMessage("Title is required.")
            .Length(3, 150).WithMessage("Title must be between 3 and 150 characters.");

        RuleFor(x => x.CourseDto.Description)
            .NotEmpty().WithMessage("Description is required.")
            .Length(10, 2000).WithMessage("Description must be between 10 and 2000 characters.");

        RuleFor(x => x.CourseDto.ImageUrl)
            .NotEmpty().WithMessage("Image URL is required.");

        RuleFor(x => x.CourseDto.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Price must be greater than or equal to 0.");

        RuleFor(x => x.CourseDto.CategoryId)
            .GreaterThan(0).WithMessage("Category ID must be greater than 0.");
    }
}