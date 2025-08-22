using FluentValidation;
using University.Api.Models;

namespace University.Api.Validators;

public class EnrollmentValidator : AbstractValidator<Enrollment>
{
    public EnrollmentValidator()
    {
        RuleFor(e => e.StudentId)
            .GreaterThan(0).WithMessage("StudentId must valid.");
        RuleFor(e => e.CourseId)
            .GreaterThan(0).WithMessage("CourseId must valid.");
        RuleFor(e => e.EnrolledOn)
            .LessThanOrEqualTo(DateTime.Today).WithMessage("EnrolledOn must be today or earlier.");
    }
}