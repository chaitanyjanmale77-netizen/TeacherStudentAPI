namespace TeacherStudentAPI.Api.Entities;

public enum UserRole
{
    Teacher,
    Student
}

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }

    public int? TeacherId { get; set; }
    public int? StudentId { get; set; }
}
