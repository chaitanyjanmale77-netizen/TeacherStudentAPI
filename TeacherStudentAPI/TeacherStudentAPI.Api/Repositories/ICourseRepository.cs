

using TeacherStudentAPI.Api.Entities;

namespace TeacherStudentAPI.Api.Repositories;

public interface ICourseRepository : IGenricRepository<Course>
{
    Task<Course?> GetWithTeacherAndEnrollmentsAsync(int id);
}