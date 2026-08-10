using Microsoft.AspNetCore.Mvc;
using TeacherStudentAPI.Api.Common;
using TeacherStudentAPI.Api.DTOs.Student;
using TeacherStudentAPI.Api.Services;

namespace TeacherStudentAPI.Api.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] StudentQueryParams queryParams)
    {
        var result = await _studentService.GetStudentsAsync(queryParams);
        return Ok(ApiResponse<PagedResult<StudentDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var student = await _studentService.GetByIdAsync(id);

        if (student is null)
            return NotFound(ApiResponse<StudentDto>.FailureResponse("Student not found"));

        return Ok(ApiResponse<StudentDto>.SuccessResponse(student));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStudentDto dto)
    {
        var created = await _studentService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            ApiResponse<StudentDto>.SuccessResponse(created, "Student created successfully"));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateStudentDto dto)
    {
        var updated = await _studentService.UpdateAsync(id, dto);

        if (!updated)
            return NotFound(ApiResponse<string>.FailureResponse("Student not found"));

        return Ok(ApiResponse<string>.SuccessResponse("", "Student updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var deleted = await _studentService.DeleteAsync(id);

        if (!deleted)
            return NotFound(ApiResponse<string>.FailureResponse("Student not found"));

        return NoContent();
    }
}
