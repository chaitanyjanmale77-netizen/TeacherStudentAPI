using AutoMapper;
using TeacherStudentAPI.Api.Common;
using TeacherStudentAPI.Api.DTOs.Course;
using TeacherStudentAPI.Api.Entities;
using TeacherStudentAPI.Api.Repositories;
using TeacherStudentAPI.Api.Specifications;

namespace TeacherStudentAPI.Api.Services;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ITeacherRepository _teacherRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<CourseService> _logger;

    public CourseService(ICourseRepository courseRepository, ITeacherRepository teacherRepository, IMapper mapper, ILogger<CourseService> logger)
    {
        _courseRepository = courseRepository;
        _teacherRepository = teacherRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<CourseDto>> GetCoursesAsync(CourseQueryParams queryParams)
    {
        _logger.LogInformation("Fetching courses with search={Search}, teacherId={TeacherId}", queryParams.Search, queryParams.TeacherId);

        var spec = new CourseSpecification(queryParams.Search, queryParams.TeacherId, queryParams.PageNumber, queryParams.PageSize);

        var courses = await _courseRepository.GetAllWithSpecAsync(spec);
        var totalCount = await _courseRepository.CountAsync(spec);

        var dtos = _mapper.Map<List<CourseDto>>(courses);

        return new PagedResult<CourseDto>(dtos, totalCount, queryParams.PageNumber, queryParams.PageSize);
    }

    public async Task<CourseDto?> GetByIdAsync(int id)
    {
        var course = await _courseRepository.GetWithTeacherAndEnrollmentsAsync(id);

        if (course is null)
        {
            _logger.LogWarning("Course with Id {CourseId} not found", id);
            return null;
        }

        return _mapper.Map<CourseDto>(course);
    }

    public async Task<CourseDto> CreateAsync(CreateCourseDto dto)
    {
        var teacher = await _teacherRepository.GetIdByAsync(dto.TeacherId);
        if (teacher is null)
        {
            _logger.LogWarning("Attempted to create course with invalid TeacherId {TeacherId}", dto.TeacherId);
            throw new InvalidOperationException($"No teacher found with Id '{dto.TeacherId}'.");
        }

        var course = _mapper.Map<Course>(dto);
        var created = await _courseRepository.AddAsync(course);

        _logger.LogInformation("Created course with Id {CourseId}", created.Id);

        var courseWithTeacher = await _courseRepository.GetWithTeacherAndEnrollmentsAsync(created.Id);
        return _mapper.Map<CourseDto>(courseWithTeacher);
    }

    public async Task<bool> UpdateAsync(int id, UpdateCourseDto dto)
    {
        var course = await _courseRepository.GetIdByAsync(id);
        if (course is null)
        {
            _logger.LogWarning("Update failed — course with Id {CourseId} not found", id);
            return false;
        }

        var teacher = await _teacherRepository.GetIdByAsync(dto.TeacherId);
        if (teacher is null)
        {
            throw new InvalidOperationException($"No teacher found with Id '{dto.TeacherId}'.");
        }

        _mapper.Map(dto, course);
        await _courseRepository.UpdateAsync(course);

        _logger.LogInformation("Updated course with Id {CourseId}", id);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var course = await _courseRepository.GetIdByAsync(id);
        if (course is null)
        {
            _logger.LogWarning("Delete failed — course with Id {CourseId} not found", id);
            return false;
        }

        await _courseRepository.DeleteAsync(course);
        _logger.LogInformation("Soft-deleted course with Id {CourseId}", id);
        return true;
    }
}
