// DTOs/Teacher/CreateTeacherDto.cs
namespace TeacherStudentAPI.Api.DTOs.Teacher;

public class CreateTeacherDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
}