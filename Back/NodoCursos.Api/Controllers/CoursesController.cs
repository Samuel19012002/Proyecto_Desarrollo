using Microsoft.AspNetCore.Mvc;
using NodoCursos.Api.Application.Interfaces;
using NodoCursos.Api.Contracts.Courses;

namespace NodoCursos.Api.Controllers;

[ApiController]
[Route("api/cursos")]
public sealed class CoursesController(ICourseService courseService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CourseResponse>>> GetAll(
        [FromQuery] string? search,
        CancellationToken cancellationToken) =>
        Ok(await courseService.GetAllAsync(search, cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var course = await courseService.GetByIdAsync(id, cancellationToken);
        return course is null ? NotFound() : Ok(course);
    }

    [HttpPost]
    public async Task<ActionResult<CourseResponse>> Create(
        SaveCourseRequest request,
        CancellationToken cancellationToken)
    {
        var course = await courseService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CourseResponse>> Update(
        int id,
        SaveCourseRequest request,
        CancellationToken cancellationToken)
    {
        var course = await courseService.UpdateAsync(id, request, cancellationToken);
        return course is null ? NotFound() : Ok(course);
    }

    [HttpPatch("{id:int}/estado")]
    public async Task<ActionResult<CourseResponse>> UpdateStatus(
        int id,
        UpdateCourseStatusRequest request,
        CancellationToken cancellationToken)
    {
        var course = await courseService.UpdateStatusAsync(id, request.IsActive, cancellationToken);
        return course is null ? NotFound() : Ok(course);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        await courseService.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
