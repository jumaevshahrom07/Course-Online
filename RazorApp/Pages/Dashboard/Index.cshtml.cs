using Application.DTOs.DashboardDto;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorApp.Pages.Dashboard;

public class Index(IDashboardService dashboardService) : PageModel
{
    public DashboardSummaryDto Summary { get; set; } = new();

    public async Task OnGetAsync()
    {
        var result = await dashboardService.GetSummaryAsync();

        if (result.IsSuccess)
        {
            Summary = result.Data!;
        }
    }
}