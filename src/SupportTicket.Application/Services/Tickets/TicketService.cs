using SupportTicket.Application.Abstractions.CurrentUser;
using SupportTicket.Application.Abstractions.Persistence.Repositories;
using SupportTicket.Application.Abstractions.Tickets;
using SupportTicket.Application.DTOs.Common;
using SupportTicket.Application.DTOs.Tickets;
using SupportTicket.Application.Exceptions;
using SupportTicket.Domain.Entities;
using SupportTicket.Domain.Enums;
using SupportTicket.Application.Abstractions.Notifications;
using SupportTicket.Application.Abstractions.Notifications.Contracts;

namespace SupportTicket.Application.Services.Tickets;

public sealed class TicketService(
    ITicketRepository ticketRepository,
    IUserRepository userRepository,
    ITicketActivityRepository activityRepository,
    ICurrentUserService currentUserService,
    ITicketNotificationService ticketNotificationService)
    : ITicketService
{
	public async Task<TicketDto> GetByIdAsync(
		Guid ticketId,
		CancellationToken cancellationToken = default)
	{
		var ticket = await ticketRepository.GetByIdAsync(
			ticketId,
			cancellationToken);

		if (ticket is null)
{
    throw new NotFoundException(
        "Ticket was not found.");
}

		if (currentUserService.IsInRole(
				UserRole.Customer.ToString()))
		{
			if (currentUserService.UserId is null)
			{
				throw new UnauthorizedAccessException(
					"Authentication is required.");
			}

			if (ticket.CreatedByUserId !=
				currentUserService.UserId.Value)
			{
				throw new ForbiddenException(
					"You do not have access to this ticket.");
			}
		}

		return MapToDto(ticket);
	}

	public async Task<PagedResult<TicketDto>> GetAllAsync(
		TicketQueryParameters parameters,
		CancellationToken cancellationToken = default)
	{
		if (parameters.Page < 1)
		{
			throw new ArgumentException(
				"Page must be greater than or equal to 1.");
		}

		if (parameters.PageSize < 1 ||
			parameters.PageSize > 100)
		{
			throw new ArgumentException(
				"Page size must be between 1 and 100.");
		}

		Guid? customerUserId = null;
                Guid? supportAgentUserId = null;

		if (currentUserService.IsInRole(
				UserRole.Customer.ToString()))
		{
			if (currentUserService.UserId is null)
			{
				throw new UnauthorizedAccessException(
					"Authentication is required.");
			}

			customerUserId =
				currentUserService.UserId.Value;
		}
if (currentUserService.IsInRole(
                UserRole.SupportAgent.ToString()))
{
    if (currentUserService.UserId is null)
    {
        throw new UnauthorizedAccessException(
                "Authentication is required.");
    }

    supportAgentUserId =
        currentUserService.UserId.Value;
}
		var (tickets, totalCount) =
        await ticketRepository.GetPagedAsync(
                parameters,
                customerUserId,
                supportAgentUserId,
                cancellationToken);

		var items = tickets?
    .Select(MapToDto)
    .ToList()
    ?? new List<TicketDto>();

		var totalPages = (int)Math.Ceiling(
			totalCount /
			(double)parameters.PageSize);

		return new PagedResult<TicketDto>(
			items,
			parameters.Page,
			parameters.PageSize,
			totalCount,
			totalPages);
	}

	public async Task<TicketDto> CreateAsync(
		string title,
		string description,
		TicketPriority priority,
		CancellationToken cancellationToken = default)
	{
		if (!currentUserService.IsAuthenticated ||
			currentUserService.UserId is null)
		{
			throw new UnauthorizedAccessException(
				"Authentication is required.");
		}

		var ticket = new Ticket(
    title,
    description,
    priority,
    currentUserService.UserId.Value);

await ticketRepository.AddAsync(
    ticket,
    cancellationToken);

var activity = new TicketActivity(
    ticket.Id,
    currentUserService.UserId.Value,
    TicketActivityType.Created,
    "Ticket created.");

await activityRepository.AddAsync(
    activity,
    cancellationToken);

await ticketRepository.SaveChangesAsync(
    cancellationToken);

return MapToDto(ticket);
	}

	public async Task AssignAsync(
    Guid ticketId,
    Guid userId,
    string rowVersion,
    CancellationToken cancellationToken = default)
{
    if (!currentUserService.IsAuthenticated ||
        currentUserService.UserId is null)
    {
        throw new UnauthorizedAccessException(
            "Authentication is required.");
    }

    if (!currentUserService.IsInRole(
            UserRole.Administrator.ToString()))
    {
        throw new ForbiddenException(
            "Only administrators can assign tickets.");
    }

    var ticket = await GetTicketAsync(
        ticketId,
        cancellationToken);

    byte[] originalRowVersion;

    try
    {
        originalRowVersion = Convert.FromBase64String(rowVersion);
    }
    catch (FormatException)
    {
        throw new ArgumentException(
            "The ticket RowVersion is invalid.");
    }

    ticketRepository.SetOriginalRowVersion(
        ticket,
        originalRowVersion);

    var agent = await userRepository.GetByIdAsync(
        userId,
        cancellationToken);

    if (agent is null)
    {
        throw new InvalidOperationException(
            "The specified user was not found.");
    }

    if (!agent.IsActive)
    {
        throw new InvalidOperationException(
            "The specified support agent is inactive.");
    }

    if (agent.Role != UserRole.SupportAgent)
    {
        throw new InvalidOperationException(
            "Tickets can only be assigned to support agents.");
    }

   ticket.AssignTo(agent.Id);

await ticketRepository.SaveChangesAsync(
    cancellationToken);

await ticketNotificationService.NotifyTicketAssignedAsync(
    new TicketAssignedNotification(
        ticket.Id,
        agent.Id),
    cancellationToken);
}
public async Task UnassignAsync(
    Guid ticketId,
    CancellationToken cancellationToken = default)
{
    if (!currentUserService.IsAuthenticated ||
        currentUserService.UserId is null)
    {
        throw new UnauthorizedAccessException(
            "Authentication is required.");
    }

    if (!currentUserService.IsInRole(
            UserRole.Administrator.ToString()))
    {
        throw new ForbiddenException(
            "Only administrators can unassign tickets.");
    }

    var ticket = await GetTicketAsync(
        ticketId,
        cancellationToken);

var previousAssignedToUserId =
    ticket.AssignedToUserId;

if (previousAssignedToUserId is null)
{
    return;
}

ticket.Unassign();

await ticketRepository.SaveChangesAsync(
    cancellationToken);

await ticketNotificationService.NotifyTicketUnassignedAsync(
    new TicketUnassignedNotification(
        ticket.Id,
        previousAssignedToUserId.Value),
    cancellationToken);
}
	public async Task ChangePriorityAsync(
    Guid ticketId,
    TicketPriority priority,
    string rowVersion,
    CancellationToken cancellationToken = default)
{
    var ticket = await GetTicketAsync(
        ticketId,
        cancellationToken);

    byte[] originalRowVersion;

    try
    {
        originalRowVersion = Convert.FromBase64String(rowVersion);
    }
    catch (FormatException)
    {
        throw new ArgumentException(
            "The ticket RowVersion is invalid.");
    }

    ticketRepository.SetOriginalRowVersion(
        ticket,
        originalRowVersion);

    var oldPriority = ticket.Priority;

    ticket.ChangePriority(priority);

    var activity = new TicketActivity(
        ticket.Id,
        currentUserService.UserId!.Value,
        TicketActivityType.PriorityChanged,
        $"Priority changed from {oldPriority} to {priority}.");

    await activityRepository.AddAsync(
        activity,
        cancellationToken);

    await ticketRepository.SaveChangesAsync(
        cancellationToken);
}

	public async Task ChangeStatusAsync(
    Guid ticketId,
    TicketStatus status,
    string rowVersion,
    CancellationToken cancellationToken = default)
{
    var ticket = await GetTicketAsync(
        ticketId,
        cancellationToken);

    byte[] originalRowVersion;

    try
    {
        originalRowVersion = Convert.FromBase64String(rowVersion);
    }
    catch (FormatException)
    {
        throw new ArgumentException(
            "The ticket RowVersion is invalid.");
    }

    ticketRepository.SetOriginalRowVersion(
        ticket,
        originalRowVersion);

    var oldStatus = ticket.Status;

    ticket.ChangeStatus(status);

    var activityType =
        status == TicketStatus.Closed
            ? TicketActivityType.Closed
            : TicketActivityType.StatusChanged;

    var activity = new TicketActivity(
        ticket.Id,
        currentUserService.UserId!.Value,
        activityType,
        $"Status changed from {oldStatus} to {status}.");

    await activityRepository.AddAsync(
        activity,
        cancellationToken);

    await ticketRepository.SaveChangesAsync(
        cancellationToken);
}

	private async Task<Ticket> GetTicketAsync(
		Guid ticketId,
		CancellationToken cancellationToken)
	{
		var ticket = await ticketRepository.GetByIdAsync(
			ticketId,
			cancellationToken);

if (ticket is null)
{
    throw new NotFoundException(
        "Ticket was not found.");
}

		return ticket;
	}

	private static TicketDto MapToDto(Ticket ticket)
	{
		return new TicketDto(
			ticket.Id,
			ticket.Title,
			ticket.Description,
			(int)ticket.Status,
			(int)ticket.Priority,
			ticket.CreatedByUserId,
			ticket.AssignedToUserId,
			ticket.ResolvedAtUtc,
			ticket.ClosedAtUtc,
			ticket.CreatedAtUtc,
			ticket.UpdatedAtUtc,
			Convert.ToBase64String(ticket.RowVersion));
	}
}