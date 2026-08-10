using AutoMapper;
using TeacherStudentAPI.Api.Common;
using TeacherStudentAPI.Api.DTOs.Teacher;
using TeacherStudentAPI.Api.Entities;
using TeacherStudentAPI.Api.Repositories;
using TeacherStudentAPI.Api.Specifications;

namespace TeacherStudentAPI.Api.Services;

public class TeacherService : ITeacherService
{
    private readonly ITeacherRepository _teacherRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<TeacherService> _logger;

    public TeacherService(ITeacherRepository teacherRepository, IMapper mapper, ILogger<TeacherService> logger)
    {
        _teacherRepository = teacherRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<TeacherDto>> GetTeachersAsync(QueryParams queryParams)
    {
        _logger.LogInformation("Fetching teachers with search={Search}, page={PageNumber}", queryParams.Search, queryParams.PageNumber);

        var spec = new TeacherSpecification(queryParams.Search, queryParams.PageNumber, queryParams.PageSize);

        var teachers = await _teacherRepository.GetAllWithSpecAsync(spec);
        var totalCount = await _teacherRepository.CountAsync(spec);

        var dtos = _mapper.Map<List<TeacherDto>>(teachers);

        return new PagedResult<TeacherDto>(dtos, totalCount, queryParams.PageNumber, queryParams.PageSize);
    }

    public async Task<TeacherDto?> GetByIdAsync(int id)
    {
        var teacher = await _teacherRepository.GetIdByAsync(id);

        if (teacher is null)
        {
            _logger.LogWarning("Teacher with Id {TeacherId} not found", id);
            return null;
        }

        return _mapper.Map<TeacherDto>(teacher);
    }

    public async Task<TeacherDto> CreateAsync(CreateTeacherDto dto)
    {
        var existing = await _teacherRepository.GetByEmailAsync(dto.Email);
        if (existing is not null)
        {
            _logger.LogWarning("Attempted to create teacher with duplicate email {Email}", dto.Email);
            throw new InvalidOperationException($"A teacher with email '{dto.Email}' already exists.");
        }

        var teacher = _mapper.Map<Teacher>(dto);
        var created = await _teacherRepository.AddAsync(teacher);

        _logger.LogInformation("Created teacher with Id {TeacherId}", created.Id);

        return _mapper.Map<TeacherDto>(created);
    }

    public async Task<bool> UpdateAsync(int id, UpdateTeacherDto dto)
    {
        var teacher = await _teacherRepository.GetIdByAsync(id);
        if (teacher is null)
        {
            _logger.LogWarning("Update failed — teacher with Id {TeacherId} not found", id);
            return false;
        }

        _mapper.Map(dto, teacher);
        await _teacherRepository.UpdateAsync(teacher);

        _logger.LogInformation("Updated teacher with Id {TeacherId}", id);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var teacher = await _teacherRepository.GetIdByAsync(id);
        if (teacher is null)
        {
            _logger.LogWarning("Delete failed — teacher with Id {TeacherId} not found", id);
            return false;
        }

        await _teacherRepository.DeleteAsync(teacher);
        _logger.LogInformation("Soft-deleted teacher with Id {TeacherId}", id);
        return true;
    }
}
