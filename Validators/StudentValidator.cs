using FluentValidation;
using University.Api.DTOs;

namespace University.Api.Validators;

public class StudentValidator : AbstractValidator<StudentDto>
{
    public StudentValidator()
    {
        RuleFor(s => s.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(50);
        
        RuleFor(s => s.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(50);
        RuleFor(s => s.DateOfBirth)
            .LessThan(DateTime.Today).WithMessage("Date of birth must be in past.");
    }
}