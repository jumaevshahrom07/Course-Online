using System.Security.Claims;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

// Cross-course "My assignments" list for a Student — separate from
// AssignmentsController because it isn't scoped to a single course, same
// reasoning as AttendanceReportsController vs AttendanceController.
[ApiController]
[Route("api/my-submissions")]
[Authorize(Roles = "Student")]
public class MySubmissionsController(IAssignmentService assignmentService) : BaseController
{
    private string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> GetMy()
    {
        var result = await assignmentService.GetMySubmissionsAsync(UserId);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }
}
