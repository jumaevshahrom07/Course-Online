using System.Security.Claims;
using Application.DTOs.AssignmentDto;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/courses/{courseId}/assignments")]
[Authorize]
public class AssignmentsController(IAssignmentService assignmentService) : BaseController
{
    private string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    private string Role => User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

    // List assignments for a course — Instructor/Admin see everything incl.
    // drafts + submission counts, Student sees only Published ones.
    [HttpGet]
    public async Task<IActionResult> GetByCourse(Guid courseId)
    {
        var result = await assignmentService.GetByCourseAsync(courseId, UserId, Role);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpPost]
    [Authorize(Policy = "ManageCourses")]
    public async Task<IActionResult> Create(Guid courseId, [FromBody] CreateAssignmentDto dto)
    {
        var result = await assignmentService.CreateAsync(courseId, UserId, Role, dto);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpPut("{assignmentId}")]
    [Authorize(Policy = "ManageCourses")]
    public async Task<IActionResult> Update(Guid courseId, Guid assignmentId, [FromBody] UpdateAssignmentDto dto)
    {
        var result = await assignmentService.UpdateAsync(assignmentId, UserId, Role, dto);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpDelete("{assignmentId}")]
    [Authorize(Policy = "ManageCourses")]
    public async Task<IActionResult> Delete(Guid courseId, Guid assignmentId)
    {
        var result = await assignmentService.DeleteAsync(assignmentId, UserId, Role);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    // Grading view — every enrolled student, submitted or not.
    [HttpGet("{assignmentId}/submissions")]
    [Authorize(Policy = "ManageCourses")]
    public async Task<IActionResult> GetSubmissions(Guid courseId, Guid assignmentId)
    {
        var result = await assignmentService.GetSubmissionsAsync(assignmentId, UserId, Role);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    // Assignment × Student heatmap for the whole course (design spec 3.4).
    [HttpGet("heatmap")]
    [Authorize(Policy = "ManageCourses")]
    public async Task<IActionResult> GetHeatmap(Guid courseId)
    {
        var result = await assignmentService.GetHeatmapAsync(courseId, UserId, Role);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpPost("{assignmentId}/submit")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Submit(Guid courseId, Guid assignmentId, [FromBody] SubmitAssignmentDto dto)
    {
        var result = await assignmentService.SubmitAsync(assignmentId, UserId, dto);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpPost("{assignmentId}/help")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> RequestHelp(Guid courseId, Guid assignmentId, [FromBody] RequestHelpDto dto)
    {
        var result = await assignmentService.RequestHelpAsync(assignmentId, UserId, dto);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpPost("{assignmentId}/grade/{studentId}")]
    [Authorize(Policy = "ManageCourses")]
    public async Task<IActionResult> Grade(Guid courseId, Guid assignmentId, string studentId, [FromBody] GradeSubmissionDto dto)
    {
        var result = await assignmentService.GradeAsync(assignmentId, studentId, UserId, Role, dto);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }
}
