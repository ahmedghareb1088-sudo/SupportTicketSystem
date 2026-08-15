using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportTicket.Application.Abstractions.Dashboard;
using SupportTicket.Application.DTOs.Dashboard;

namespace SupportTicket.API.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public sealed class DashboardController(
    IDashboardService dashboardService)
    : ControllerBase
{
    [HttpGet("summary")]
    [Authorize(Roles = "SupportAgent,Administrator")]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary(
        CancellationToken cancellationToken)
    {
        var summary = await dashboardService.GetSummaryAsync(
            cancellationToken);

        return Ok(summary);
    }
}