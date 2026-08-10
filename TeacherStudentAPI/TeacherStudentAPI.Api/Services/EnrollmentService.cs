using AutoMapper;
using TeacherStudentAPI.Api.Common;
using TeacherStudentAPI.Api.DTOs.Enrollment;
using TeacherStudentAPI.Api.Entities;
using TeacherStudentAPI.Api.Repositories;
using TeacherStudentAPI.Api.Specifications;

namespace TeacherStudentAPI.Api.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly IGenricRepository<Enrollment> _enrollmentRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<EnrollmentService> _logger;

    public EnrollmentService(
        IGenricRepository<Enrollment> enrollmentRepository,
        IStudentRepository studentRepository,
        ICourseRepository courseRepository,
        IMapper mapper,
        ILogger<EnrollmentService> logger)
    {
        _enrollmentRepository = enrollmentRepository;
        _studentRepository = studentRepository;
        _courseRepository = courseRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<EnrollmentDto>> GetEnrollmentsAsync(QueryParams queryParams)
    {
        var spec = new EnrollmentSpecification(queryParams.PageNumber, queryParams.PageSize);

        var enrollments = await _enrollmentRepository.GetAllWithSpecAsync(spec);
        var totalCount = await _enrollmentRepository.CountAsync(spec);

        var dtos = _mapper.Map<List<EnrollmentDto>>(enrollments);

        return new PagedResult<EnrollmentDto>(dtos, totalCount, queryParams.PageNumber, queryParams.PageSize);
    }

    public async Task<EnrollmentDto> CreateAsync(CreateEnrollmentDto dto)
    {
        var student = await _studentRepository.GetIdByAsync(dto.StudentId);
        if (student is null)
            throw new InvalidOperationException($"No student found with Id '{dto.StudentId}'.");

        var course = await _courseRepository.GetIdByAsync(dto.CourseId);
        if (course is null)
            throw new InvalidOperationException($"No course found with Id '{dto.CourseId}'.");

        var duplicateSpec = new EnrollmentSpecification(dto.StudentId, dto.CourseId);
        var existing = await _enrollmentRepository.GetAllWithSpecAsync(duplicateSpec);
        if (existing.Any())
        {
            _logger.LogWarning("Student {StudentId} already enrolled in course {CourseId}", dto.StudentId, dto.CourseId);
            throw new InvalidOperationException("Student is already enrolled in this course.");
        }

        var enrollment = _mapper.Map<Enrollment>(dto);
        var created = await _enrollmentRepository.AddAsync(enrollment);

        _logger.LogInformation("Enrolled student {StudentId} in course {CourseId}", dto.StudentId, dto.CourseId);

        var full = await _studentRepository.GetWithEnrollmentsAsync(dto.StudentId);
        var matchedEnrollment = full!.Enrollments.First(e => e.Id == created.Id);
        return _mapper.Map<EnrollmentDto>(matchedEnrollment);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var enrollment = await _enrollmentRepository.GetIdByAsync(id);
        if (enrollment is null)
        {
            _logger.LogWarning("Delete failed — enrollment with Id {EnrollmentId} not found", id);
            return false;
        }

        await _enrollmentRepository.DeleteAsync(enrollment);
        _logger.LogInformation("Soft-deleted enrollment with Id {EnrollmentId}", id);
        return true;
    }
}
