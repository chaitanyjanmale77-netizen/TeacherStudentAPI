using TeacherStudentAPI.Api.Common;
using TeacherStudentAPI.Api.DTOs.Student;

namespace TeacherStudentAPI.Api.Services;

public interface IStudentService
{
    Task<PagedResult<StudentDto>> GetStudentsAsync(StudentQueryParams queryParams);
    Task<StudentDto?> GetByIdAsync(int id);
    Task<StudentDto> CreateAsync(CreateStudentDto dto);
    Task<bool> UpdateAsync(int id, UpdateStudentDto dto);
    Task<bool> DeleteAsync(int id);
}
