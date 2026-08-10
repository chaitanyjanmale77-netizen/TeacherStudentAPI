// DTOs/Enrollment/CreateEnrollmentDto.cs
namespace TeacherStudentAPI.Api.DTOs.Enrollment;

public class CreateEnrollmentDto
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
}