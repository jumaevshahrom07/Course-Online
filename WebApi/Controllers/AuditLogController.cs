using System.Security.Claims;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/audit-log")]
[Authorize(Policy = "ViewAuditLog")]
public class AuditLogController(IAuditLogService auditLogService) : BaseController
{
    private string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    private string Role => User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

    // SuperAdmin: full platform log. Admin: own actions only (see
    // AuditLogService for why the "own objects" half of the matrix is
    // simplified). count defaults to 50 — matches the "last 10 critical
    // actions" widget from the design spec, with headroom for a fuller page.
    [HttpGet]
    public async Task<IActionResult> GetRecent([FromQuery] int count = 50)
    {
        var result = await auditLogService.GetRecentAsync(count, UserId, Role);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }
}
