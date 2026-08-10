// DTOs/Course/CreateCourseDto.cs
namespace TeacherStudentAPI.Api.DTOs.Course;

public class CreateCourseDto
{
    public string Title { get; set; } = string.Empty;
    public int TeacherId { get; set; }
}