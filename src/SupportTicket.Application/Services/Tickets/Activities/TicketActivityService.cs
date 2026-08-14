using SupportTicket.Application.Abstractions.CurrentUser;
using SupportTicket.Application.Abstractions.Persistence.Repositories;
using SupportTicket.Application.Abstractions.Tickets;
using SupportTicket.Application.DTOs.Tickets;
using SupportTicket.Application.Exceptions;
using SupportTicket.Domain.Entities;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.Services.Tickets.Activities;

public sealed class TicketActivityService(
    ITicketActivityRepository activityRepository,
    ITicketRepository ticketRepository,
    ICurrentUserService currentUserService)
    : ITicketActivityService
{
    public async Task<IReadOnlyList<TicketActivityDto>> GetByTicketIdAsync(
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

        EnsureCanAccessTicket(ticket);

        var activities = await activityRepository.GetByTicketIdAsync(
            ticketId,
            cancellationToken);

        return activities
            .Select(MapToDto)
            .ToList();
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

    private static TicketActivityDto MapToDto(
        TicketActivity activity)
    {
        return new TicketActivityDto(
            activity.Id,
            activity.TicketId,
            activity.PerformedByUserId,
            activity.Type,
            activity.Description,
            activity.CreatedAtUtc);
    }
}