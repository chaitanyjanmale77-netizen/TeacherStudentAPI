using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeacherStudentAPI.Api.Common;
using TeacherStudentAPI.Api.DTOs.Course;
using TeacherStudentAPI.Api.Services;

namespace TeacherStudentAPI.Api.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] CourseQueryParams queryParams)
    {
        var result = await _courseService.GetCoursesAsync(queryParams);
        return Ok(ApiResponse<PagedResult<CourseDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var course = await _courseService.GetByIdAsync(id);

        if (course is null)
            return NotFound(ApiResponse<CourseDto>.FailureResponse("Course not found"));

        return Ok(ApiResponse<CourseDto>.SuccessResponse(course));
    }

    [Authorize(Roles = "Teacher")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCourseDto dto)
    {
        var created = await _courseService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            ApiResponse<CourseDto>.SuccessResponse(created, "Course created successfully"));
    }

    [Authorize(Roles = "Teacher")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateCourseDto dto)
    {
        var updated = await _courseService.UpdateAsync(id, dto);

        if (!updated)
            return NotFound(ApiResponse<string>.FailureResponse("Course not found"));

        return Ok(ApiResponse<string>.SuccessResponse("", "Course updated successfully"));
    }

    [Authorize(Roles = "Teacher")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var deleted = await _courseService.DeleteAsync(id);

        if (!deleted)
            return NotFound(ApiResponse<string>.FailureResponse("Course not found"));

        return NoContent();
    }
}
