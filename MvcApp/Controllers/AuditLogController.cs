using Microsoft.AspNetCore.Mvc;
using MvcApp.Filters;
using MvcApp.Models.AuditLog;
using MvcApp.Services;

namespace MvcApp.Controllers;

// SuperAdmin sees the full platform log; Admin sees own actions only
// (enforced server-side by the ViewAuditLog policy + AuditLogService — this
// page-level check is just UX, not the real gate).
[JwtSessionAuthorize(Roles = new[] { "SuperAdmin", "Admin" })]
public class AuditLogController : Controller
{
    private readonly IApiService _apiService;

    public AuditLogController(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index(int count = 100)
    {
        ViewData["Title"] = "Audit Log";
        ViewData["ActiveMenu"] = "AuditLog";
        ViewData["PageDescription"] = "Кто и когда менял роли, удалял пользователей и аккаунты";

        var response = await _apiService.GetAsync<List<AuditLogEntryDto>>($"api/audit-log?count={count}");
        var entries = response.IsSuccess && response.Data is not null
            ? response.Data
            : new List<AuditLogEntryDto>();

        if (!response.IsSuccess)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? "Не удалось загрузить журнал действий.";
        }

        return View(entries);
    }
}
