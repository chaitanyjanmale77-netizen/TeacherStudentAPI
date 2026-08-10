namespace TeacherStudentAPI.Api.Entities;

public class Course : BaseEntity
{
    public string Title { get; set; } = string.Empty;

    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
