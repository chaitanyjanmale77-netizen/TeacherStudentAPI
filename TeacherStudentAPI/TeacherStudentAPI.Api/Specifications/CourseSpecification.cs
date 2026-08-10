using TeacherStudentAPI.Api.Entities;

namespace TeacherStudentAPI.Api.Specifications;

public class CourseSpecification : BaseSpecification<Course>
{
    public CourseSpecification(string? search, int? teacherId, int pageNumber, int pageSize)
        : base(c =>
            (string.IsNullOrEmpty(search) || c.Title.Contains(search)) &&
            (!teacherId.HasValue || c.TeacherId == teacherId.Value))
    {
        AddInclude(c => c.Teacher);
        ApplyOrderBy(c => c.Title);
        ApplyPaging((pageNumber - 1) * pageSize, pageSize);
    }

    public CourseSpecification(int id) : base(c => c.Id == id)
    {
        AddInclude(c => c.Teacher);
        AddInclude(c => c.Enrollments);
    }
}
