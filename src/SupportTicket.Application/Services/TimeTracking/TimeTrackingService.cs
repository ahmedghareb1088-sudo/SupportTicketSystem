using SupportTicket.Application.Abstractions.CurrentUser;
using SupportTicket.Application.Abstractions.Persistence.Repositories;
using SupportTicket.Application.Abstractions.TimeTracking;
using SupportTicket.Application.DTOs.TimeTracking;
using SupportTicket.Application.Exceptions;
using SupportTicket.Domain.Entities;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.Services.TimeTracking;

public sealed class TimeTrackingService(
    ITimeEntryRepository timeEntryRepository,
    ITicketRepository ticketRepository,
    ITicketActivityRepository activityRepository,
    ICurrentUserService currentUserService)
    : ITimeTrackingService
{
    public async Task<TimeEntryDto> AddAsync(
        Guid ticketId,
        DateOnly workDate,
        int durationMinutes,
        string? description,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        var ticket = await GetTicketAsync(
            ticketId,
            cancellationToken);

        EnsureCanAccessTicket(ticket);

        var timeEntry = new TimeEntry(
            ticketId,
            userId,
            workDate,
            durationMinutes,
            description);

        await timeEntryRepository.AddAsync(
            timeEntry,
            cancellationToken);

        var activity = new TicketActivity(
            ticketId,
            userId,
            TicketActivityType.TimeLogged,
            $"Time logged: {durationMinutes} minutes.");

        await activityRepository.AddAsync(
            activity,
            cancellationToken);

        await timeEntryRepository.SaveChangesAsync(
            cancellationToken);

        return MapToDto(timeEntry);
    }

    public async Task<IReadOnlyList<TimeEntryDto>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        var ticket = await GetTicketAsync(
            ticketId,
            cancellationToken);

        EnsureCanAccessTicket(ticket);

        var entries = await timeEntryRepository.GetByTicketIdAsync(
            ticketId,
            cancellationToken);

        return entries
            .Select(MapToDto)
            .ToList();
    }

    public async Task<int> GetTotalMinutesAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        var ticket = await GetTicketAsync(
            ticketId,
            cancellationToken);

        EnsureCanAccessTicket(ticket);

        return await timeEntryRepository.GetTotalMinutesByTicketIdAsync(
            ticketId,
            cancellationToken);
    }

    private Guid GetCurrentUserId()
    {
        if (!currentUserService.IsAuthenticated ||
            currentUserService.UserId is null)
        {
            throw new UnauthorizedAccessException(
                "Authentication is required.");
        }

        return currentUserService.UserId.Value;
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

    private void EnsureCanAccessTicket(Ticket ticket)
    {
        if (currentUserService.IsInRole(
                UserRole.Administrator.ToString()) ||
            currentUserService.IsInRole(
                UserRole.SupportAgent.ToString()))
        {
            return;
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

            return;
        }

        throw new ForbiddenException(
            "You do not have permission to access this ticket.");
    }

    private static TimeEntryDto MapToDto(
        TimeEntry timeEntry)
    {
        return new TimeEntryDto(
            timeEntry.Id,
            timeEntry.TicketId,
            timeEntry.UserId,
            timeEntry.WorkDate,
            timeEntry.DurationMinutes,
            timeEntry.Description,
            timeEntry.CreatedAtUtc,
            timeEntry.UpdatedAtUtc);
    }
}