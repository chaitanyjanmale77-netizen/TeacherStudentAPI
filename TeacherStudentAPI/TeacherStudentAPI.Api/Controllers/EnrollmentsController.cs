using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherStudentAPI.Api.Common;
using TeacherStudentAPI.Api.DTOs.Enrollment;
using TeacherStudentAPI.Api.Services;

namespace TeacherStudentAPI.Api.Controllers;

[ApiController]
[Route("api/enrollments")]
[Authorize] // every action here requires SOME logged-in user, unless overridden per-action
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentService _enrollmentService;

    public EnrollmentsController(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] QueryParams queryParams)
    {
        var result = await _enrollmentService.GetEnrollmentsAsync(queryParams);
        return Ok(ApiResponse<PagedResult<EnrollmentDto>>.SuccessResponse(result));
    }

    [Authorize(Roles = "Student")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEnrollmentDto dto)
    {
        var created = await _enrollmentService.CreateAsync(dto);
        return StatusCode(201, ApiResponse<EnrollmentDto>.SuccessResponse(created, "Enrollment created successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var deleted = await _enrollmentService.DeleteAsync(id);

        if (!deleted)
            return NotFound(ApiResponse<string>.FailureResponse("Enrollment not found"));

        return NoContent();
    }
}
