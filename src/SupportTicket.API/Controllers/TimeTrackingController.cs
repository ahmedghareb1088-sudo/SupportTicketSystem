using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportTicket.Application.Abstractions.TimeTracking;
using SupportTicket.Application.DTOs.TimeTracking;


namespace SupportTicket.API.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:guid}/time-entries")]
[Authorize]
public sealed class TimeTrackingController(
    ITimeTrackingService timeTrackingService)
    : ControllerBase
{
	[HttpPost]
	[Authorize(Roles = "SupportAgent,Administrator")]
	public async Task<ActionResult<TimeEntryDto>> Add(
	Guid ticketId,
	[FromBody] AddTimeEntryRequest request,
	CancellationToken cancellationToken)
	{
		var timeEntry = await timeTrackingService.AddAsync(
			ticketId,
			request.WorkDate,
			request.DurationMinutes,
			request.Description,
			cancellationToken);

		return StatusCode(
			StatusCodes.Status201Created,
			timeEntry);
	}

	[HttpGet]
    [Authorize(Roles = "Customer,SupportAgent,Administrator")]
    public async Task<ActionResult<IReadOnlyList<TimeEntryDto>>> GetByTicket(
        Guid ticketId,
        CancellationToken cancellationToken)
    {
        var entries = await timeTrackingService.GetByTicketIdAsync(
            ticketId,
            cancellationToken);

        return Ok(entries);
    }

	[HttpGet("total")]
	[Authorize(Roles = "Customer,SupportAgent,Administrator")]
	public async Task<ActionResult<TicketTimeTotalDto>> GetTotal(
	 Guid ticketId,
	 CancellationToken cancellationToken)
	{
		var totalMinutes = await timeTrackingService.GetTotalMinutesAsync(
			ticketId,
			cancellationToken);

		return Ok(
			new TicketTimeTotalDto(
				ticketId,
				totalMinutes));
	}
}

public sealed record AddTimeEntryRequest(
    DateOnly WorkDate,
    int DurationMinutes,
    string? Description);