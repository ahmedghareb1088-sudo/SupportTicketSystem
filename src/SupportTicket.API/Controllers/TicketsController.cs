using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportTicket.Application.Abstractions.Tickets;
using SupportTicket.Application.DTOs.Tickets;
using SupportTicket.Application.DTOs.Common;
namespace SupportTicket.API.Controllers;
using Microsoft.AspNetCore.RateLimiting;

[ApiController]
[Route("api/tickets")]
[Authorize]
[EnableRateLimiting("General")]
public sealed class TicketsController(
    ITicketService ticketService)
    : ControllerBase
{

	[HttpGet]
	[Authorize(Roles = "Customer,SupportAgent,Administrator")]
	public async Task<ActionResult<PagedResult<TicketDto>>> GetAll(
	[FromQuery] TicketQueryParameters parameters,
	CancellationToken cancellationToken)
	{
		var tickets = await ticketService.GetAllAsync(
			parameters,
			cancellationToken);

		return Ok(tickets);
	}
	[HttpGet("{ticketId:guid}")]
	[Authorize(Roles = "Customer,SupportAgent,Administrator")]
	public async Task<ActionResult<TicketDto>> GetById(
	Guid ticketId,
	CancellationToken cancellationToken)
	{
		var ticket = await ticketService.GetByIdAsync(
			ticketId,
			cancellationToken);

		return Ok(ticket);
	}

	[HttpPost]
	[Authorize(Roles = "Customer")]
	public async Task<ActionResult<TicketDto>> Create(
	[FromBody] CreateTicketRequest request,
	CancellationToken cancellationToken)
	{
		var ticket = await ticketService.CreateAsync(
			request.Title,
			request.Description,
			request.Priority,
			cancellationToken);

		return CreatedAtAction(
			nameof(GetById),
			new { ticketId = ticket.Id },
			ticket);
	}

	[HttpPut("{ticketId:guid}/assignment")]
[Authorize(Roles = "Administrator")]
public async Task<IActionResult> Assign(
    Guid ticketId,
    [FromBody] AssignTicketRequest request,
    CancellationToken cancellationToken)
{
    await ticketService.AssignAsync(
    ticketId,
    request.UserId,
    request.RowVersion,
    cancellationToken);

    return NoContent();
}
    [HttpDelete("{ticketId:guid}/assignment")]
[Authorize(Roles = "Administrator")]
public async Task<IActionResult> Unassign(
    Guid ticketId,
    CancellationToken cancellationToken)
{
    await ticketService.UnassignAsync(
        ticketId,
        cancellationToken);

    return NoContent();
}

    [HttpPut("{ticketId:guid}/priority")]
	[Authorize(Policy = "AdminOrAgent")]
	public async Task<IActionResult> ChangePriority(
        Guid ticketId,
        [FromBody] ChangeTicketPriorityRequest request,
        CancellationToken cancellationToken)
    {
        await ticketService.ChangePriorityAsync(
    ticketId,
    request.Priority,
    request.RowVersion,
    cancellationToken);

        return NoContent();
    }

 [HttpPut("{ticketId:guid}/status")]
[Authorize(Policy = "AdminOrAgent")]
public async Task<IActionResult> ChangeStatus(
    Guid ticketId,
    [FromBody] ChangeTicketStatusRequest request,
    CancellationToken cancellationToken)
{
    await ticketService.ChangeStatusAsync(
        ticketId,
        request.Status,
        request.RowVersion,
        cancellationToken);

    return NoContent();
}
}
