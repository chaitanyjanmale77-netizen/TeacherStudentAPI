using FluentValidation;
using TeacherStudentAPI.Api.DTOs.Enrollment;

namespace TeacherStudentAPI.Api.Validators;

public class CreateEnrollmentDtoValidator : AbstractValidator<CreateEnrollmentDto>
{
    public CreateEnrollmentDtoValidator()
    {
        RuleFor(x => x.StudentId).GreaterThan(0).WithMessage("Valid StudentId is required");
        RuleFor(x => x.CourseId).GreaterThan(0).WithMessage("Valid CourseId is required");
    }
}
