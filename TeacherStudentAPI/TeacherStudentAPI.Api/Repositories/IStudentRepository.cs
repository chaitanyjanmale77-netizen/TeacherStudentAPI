using TeacherStudentAPI.Api.Entities;

public interface IStudentRepository : IGenricRepository<Student>
{
    Task<Student?> GetByEmailAsync(string email);
    Task<Student?> GetWithEnrollmentsAsync(int id);
}