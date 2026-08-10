using TeacherStudentAPI.Api.Common;
using TeacherStudentAPI.Api.DTOs.Course;

namespace TeacherStudentAPI.Api.Services;

public interface ICourseService
{
    Task<PagedResult<CourseDto>> GetCoursesAsync(CourseQueryParams queryParams);
    Task<CourseDto?> GetByIdAsync(int id);
    Task<CourseDto> CreateAsync(CreateCourseDto dto);
    Task<bool> UpdateAsync(int id, UpdateCourseDto dto);
    Task<bool> DeleteAsync(int id);
}
