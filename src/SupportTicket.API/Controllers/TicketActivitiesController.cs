using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportTicket.Application.Abstractions.Tickets;
using SupportTicket.Application.DTOs.Tickets;

namespace SupportTicket.API.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:guid}/activities")]
[Authorize]
public sealed class TicketActivitiesController(
    ITicketActivityService activityService)
    : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "Customer,SupportAgent,Administrator")]
    public async Task<ActionResult<IReadOnlyList<TicketActivityDto>>> GetByTicket(
        Guid ticketId,
        CancellationToken cancellationToken)
    {
        var activities = await activityService.GetByTicketIdAsync(
            ticketId,
            cancellationToken);

        return Ok(activities);
    }
}