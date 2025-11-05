using FluentValidation;

namespace MyApp.Application.Features.Courses.Commands;

public class UpdateCourseCommandValidator : AbstractValidator<UpdateCourseCommand>
{
    public UpdateCourseCommandValidator()
    {
        RuleFor(x => x.CourseDto.Title)
            .Length(3, 150).WithMessage("Title must be between 3 and 150 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.CourseDto.Title));

        RuleFor(x => x.CourseDto.Description)
            .Length(10, 2000).WithMessage("Description must be between 10 and 2000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.CourseDto.Description));

        RuleFor(x => x.CourseDto.ImageUrl)
            .NotEmpty().WithMessage("Image URL is required.")
            .When(x => !string.IsNullOrWhiteSpace(x.CourseDto.ImageUrl));

        RuleFor(x => x.CourseDto.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Price must be greater than or equal to 0.")
            .When(x => x.CourseDto.Price > 0 || x.CourseDto.Price == 0);

        RuleFor(x => x.CourseDto.CategoryId)
            .GreaterThan(0).WithMessage("Category ID must be greater than 0.")
            .When(x => x.CourseDto.CategoryId > 0);
    }
}