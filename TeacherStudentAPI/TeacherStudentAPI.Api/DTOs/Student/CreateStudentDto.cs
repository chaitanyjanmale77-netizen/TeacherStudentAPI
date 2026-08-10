// DTOs/Student/CreateStudentDto.cs
namespace TeacherStudentAPI.Api.DTOs.Student;

public class CreateStudentDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
}