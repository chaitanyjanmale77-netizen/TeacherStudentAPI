using TeacherStudentAPI.Api.Common;
using TeacherStudentAPI.Api.DTOs.Teacher;

namespace TeacherStudentAPI.Api.Services;

public interface ITeacherService
{
    Task<PagedResult<TeacherDto>> GetTeachersAsync(QueryParams queryParams);
    Task<TeacherDto?> GetByIdAsync(int id);
    Task<TeacherDto> CreateAsync(CreateTeacherDto dto);
    Task<bool> UpdateAsync(int id, UpdateTeacherDto dto);
    Task<bool> DeleteAsync(int id);
}
