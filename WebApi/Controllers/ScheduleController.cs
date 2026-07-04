using System.Security.Claims;
using Application.DTOs.ScheduleDto;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/courses/{courseId}/schedule")]
[Authorize]
public class ScheduleController(IScheduleService scheduleService) : BaseController
{
    private string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    private string Role => User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> GetByCourse(Guid courseId)
    {
        var result = await scheduleService.GetByCourseAsync(courseId, UserId, Role);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpPost]
    [Authorize(Policy = "ManageSchedule")]
    public async Task<IActionResult> Create(Guid courseId, [FromBody] UpsertScheduleSlotDto dto)
    {
        var result = await scheduleService.CreateAsync(courseId, UserId, Role, dto);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpPut("{slotId}")]
    [Authorize(Policy = "ManageSchedule")]
    public async Task<IActionResult> Update(Guid courseId, Guid slotId, [FromBody] UpsertScheduleSlotDto dto)
    {
        var result = await scheduleService.UpdateAsync(slotId, UserId, Role, dto);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpDelete("{slotId}")]
    [Authorize(Policy = "ManageSchedule")]
    public async Task<IActionResult> Delete(Guid courseId, Guid slotId)
    {
        var result = await scheduleService.DeleteAsync(slotId, UserId, Role);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }
}
