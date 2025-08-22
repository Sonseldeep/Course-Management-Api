using FluentValidation;
using University.Api.DTOs;

namespace University.Api.Validators;

public class CourseValidator : AbstractValidator<CourseDto>
{
    public CourseValidator()
    {
        RuleFor(c => c.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(100);
        
        RuleFor(c => c.Credits)
            .InclusiveBetween(1,10).WithMessage("Credits must be between 1 and 10.");
    }
}