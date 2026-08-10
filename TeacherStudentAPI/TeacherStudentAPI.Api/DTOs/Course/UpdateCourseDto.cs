// DTOs/Course/UpdateCourseDto.cs
namespace TeacherStudentAPI.Api.DTOs.Course;

public class UpdateCourseDto
{
    public string Title { get; set; } = string.Empty;
    public int TeacherId { get; set; }
}