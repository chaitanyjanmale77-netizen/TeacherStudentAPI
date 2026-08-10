// Specifications/TeacherSpecification.cs
using TeacherStudentAPI.Api.Entities;

namespace TeacherStudentAPI.Api.Specifications;

public class TeacherSpecification : BaseSpecification<Teacher>
{
    public TeacherSpecification(string? search, int pageNumber, int pageSize)
        : base(t => string.IsNullOrEmpty(search) ||
                    t.FirstName.Contains(search) ||
                    t.LastName.Contains(search) ||
                    t.Email.Contains(search) ||
                    t.Subject.Contains(search))
    {
        AddInclude(t => t.Courses);
        ApplyOrderBy(t => t.FirstName);
        ApplyPaging((pageNumber - 1) * pageSize, pageSize);
    }
}