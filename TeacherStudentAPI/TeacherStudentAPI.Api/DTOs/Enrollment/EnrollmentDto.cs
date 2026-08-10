// DTOs/Enrollment/EnrollmentDto.cs
namespace TeacherStudentAPI.Api.DTOs.Enrollment;

public class EnrollmentDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty; // flattened
    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty; // flattened
    public DateTime EnrolledAt { get; set; }
}