

using TeacherStudentAPI.Api.Entities;

namespace TeacherStudentAPI.Api.Repositories;

public interface ITeacherRepository : IGenricRepository<Teacher>
{
    Task<Teacher?> GetByEmailAsync(string email);
    Task<Teacher?> GetWithCoursesAsync(int id);
}