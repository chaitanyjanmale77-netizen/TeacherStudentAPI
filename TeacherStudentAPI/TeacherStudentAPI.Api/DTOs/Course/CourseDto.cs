// DTOs/Course/CourseDto.cs
namespace TeacherStudentAPI.Api.DTOs.Course;

public class CourseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int TeacherId { get; set; }
    public string TeacherName { get; set; } = string.Empty; // flattened field
}