using FluentValidation;
using TeacherStudentAPI.Api.DTOs.Course;

namespace TeacherStudentAPI.Api.Validators;

public class UpdateCourseDtoValidator : AbstractValidator<UpdateCourseDto>
{
    public UpdateCourseDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TeacherId).GreaterThan(0);
    }
}
