using TeacherStudentAPI.Api.Common;
using TeacherStudentAPI.Api.DTOs.Enrollment;

namespace TeacherStudentAPI.Api.Services;

public interface IEnrollmentService
{
    Task<PagedResult<EnrollmentDto>> GetEnrollmentsAsync(QueryParams queryParams);
    Task<EnrollmentDto> CreateAsync(CreateEnrollmentDto dto);
    Task<bool> DeleteAsync(int id);
}
