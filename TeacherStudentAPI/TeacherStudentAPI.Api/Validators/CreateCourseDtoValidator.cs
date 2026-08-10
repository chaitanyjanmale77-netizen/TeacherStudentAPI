using FluentValidation;
using TeacherStudentAPI.Api.DTOs.Course;

namespace TeacherStudentAPI.Api.Validators;

public class CreateCourseDtoValidator : AbstractValidator<CreateCourseDto>
{
    public CreateCourseDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TeacherId).GreaterThan(0).WithMessage("Valid TeacherId is required");
    }
}
