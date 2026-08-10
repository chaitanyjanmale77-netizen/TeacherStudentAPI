using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherStudentAPI.Api.Common;
using TeacherStudentAPI.Api.DTOs.Teacher;
using TeacherStudentAPI.Api.Services;

namespace TeacherStudentAPI.Api.Controllers;

[ApiController]
[Route("api/teachers")]
public class TeachersController : ControllerBase
{
    private readonly ITeacherService _teacherService;

    public TeachersController(ITeacherService teacherService)
    {
        _teacherService = teacherService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] QueryParams queryParams)
    {
        var result = await _teacherService.GetTeachersAsync(queryParams);
        return Ok(ApiResponse<PagedResult<TeacherDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var teacher = await _teacherService.GetByIdAsync(id);

        if (teacher is null)
            return NotFound(ApiResponse<TeacherDto>.FailureResponse("Teacher not found"));

        return Ok(ApiResponse<TeacherDto>.SuccessResponse(teacher));
    }

    [Authorize(Roles = "Teacher")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTeacherDto dto)
    {
        var created = await _teacherService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            ApiResponse<TeacherDto>.SuccessResponse(created, "Teacher created successfully"));
    }

    [Authorize(Roles = "Teacher")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateTeacherDto dto)
    {
        var updated = await _teacherService.UpdateAsync(id, dto);

        if (!updated)
            return NotFound(ApiResponse<string>.FailureResponse("Teacher not found"));

        return Ok(ApiResponse<string>.SuccessResponse("", "Teacher updated successfully"));
    }

    [Authorize(Roles = "Teacher")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var deleted = await _teacherService.DeleteAsync(id);

        if (!deleted)
            return NotFound(ApiResponse<string>.FailureResponse("Teacher not found"));

        return NoContent();
    }
}
