using FluentValidation;
using TeacherStudentAPI.Api.DTOs.Student;

namespace TeacherStudentAPI.Api.Validators;

public class CreateStudentDtoValidator : AbstractValidator<CreateStudentDto>
{
    public CreateStudentDtoValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().WithMessage("First name is required").MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().WithMessage("Last name is required").MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required").EmailAddress().WithMessage("Invalid email format");
        RuleFor(x => x.Age).InclusiveBetween(5, 100).WithMessage("Age must be between 5 and 100");
    }
}
