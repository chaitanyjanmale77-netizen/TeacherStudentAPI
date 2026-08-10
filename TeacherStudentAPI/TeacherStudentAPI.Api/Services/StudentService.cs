using AutoMapper;
using TeacherStudentAPI.Api.Common;
using TeacherStudentAPI.Api.DTOs.Student;
using TeacherStudentAPI.Api.Entities;

using TeacherStudentAPI.Api.Repositories;
using TeacherStudentAPI.Api.Specifications;

namespace TeacherStudentAPI.Api.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<StudentService> _logger;

    public StudentService(IStudentRepository studentRepository, IMapper mapper, ILogger<StudentService> logger)
    {
        _studentRepository = studentRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<StudentDto>> GetStudentsAsync(StudentQueryParams queryParams)
    {
        _logger.LogInformation("Fetching students with search={Search}, page={PageNumber}", queryParams.Search, queryParams.PageNumber);

        var spec = new StudentSpecification(queryParams.Search, queryParams.MinAge, queryParams.MaxAge, queryParams.PageNumber, queryParams.PageSize);

        var students = await _studentRepository.GetAllWithSpecAsync(spec);
        var totalCount = await _studentRepository.CountAsync(spec);

        var dtos = _mapper.Map<List<StudentDto>>(students);

        return new PagedResult<StudentDto>(dtos, totalCount, queryParams.PageNumber, queryParams.PageSize);
    }

    public async Task<StudentDto?> GetByIdAsync(int id)
    {
        var student = await _studentRepository.GetIdByAsync(id);

        if (student is null)
        {
            _logger.LogWarning("Student with Id {StudentId} not found", id);
            return null;
        }

        return _mapper.Map<StudentDto>(student);
    }

    public async Task<StudentDto> CreateAsync(CreateStudentDto dto)
    {
        var existing = await _studentRepository.GetByEmailAsync(dto.Email);
        if (existing is not null)
        {
            _logger.LogWarning("Attempted to create student with duplicate email {Email}", dto.Email);
            throw new InvalidOperationException($"A student with email '{dto.Email}' already exists.");
        }

        var student = _mapper.Map<Student>(dto);
        var created = await _studentRepository.AddAsync(student);

        _logger.LogInformation("Created student with Id {StudentId}", created.Id);

        return _mapper.Map<StudentDto>(created);
    }

    public async Task<bool> UpdateAsync(int id, UpdateStudentDto dto)
    {
        var student = await _studentRepository.GetIdByAsync(id);
        if (student is null)
        {
            _logger.LogWarning("Update failed — student with Id {StudentId} not found", id);
            return false;
        }

        _mapper.Map(dto, student);
        await _studentRepository.UpdateAsync(student);

        _logger.LogInformation("Updated student with Id {StudentId}", id);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _studentRepository.GetIdByAsync(id);
        if (student is null)
        {
            _logger.LogWarning("Delete failed — student with Id {StudentId} not found", id);
            return false;
        }

        await _studentRepository.DeleteAsync(student);
        _logger.LogInformation("Soft-deleted student with Id {StudentId}", id);
        return true;
    }
}
