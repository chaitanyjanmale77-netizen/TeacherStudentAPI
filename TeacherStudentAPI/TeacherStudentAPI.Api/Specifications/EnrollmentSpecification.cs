

using TeacherStudentAPI.Api.Entities;

namespace TeacherStudentAPI.Api.Specifications;

public class EnrollmentSpecification : BaseSpecification<Enrollment>
{
    public EnrollmentSpecification(int pageNumber, int pageSize)
    {
        AddInclude(e => e.Student);
        AddInclude(e => e.Course);
        ApplyOrderByDescending(e => e.EnrolledAt);
        ApplyPaging((pageNumber - 1) * pageSize, pageSize);
    }


}
