using TeacherStudentAPI.Api.Entities;

namespace TeacherStudentAPI.Api.Specifications;

public class StudentSpecification : BaseSpecification<Student>
{
    public StudentSpecification(string? search, int? minAge, int? maxAge, int pageNumber, int pageSize)
        : base(s =>
            (string.IsNullOrEmpty(search) ||
                s.FirstName.Contains(search) ||
                s.LastName.Contains(search) ||
                s.Email.Contains(search)) &&
            (!minAge.HasValue || s.Age >= minAge.Value) &&
            (!maxAge.HasValue || s.Age <= maxAge.Value))
    {
        AddInclude(s => s.Enrollments);
        ApplyOrderBy(s => s.FirstName);
        ApplyPaging((pageNumber - 1) * pageSize, pageSize);
    }

    public StudentSpecification(int id) : base(s => s.Id == id)
    {
        AddInclude(s => s.Enrollments);
    }
}
