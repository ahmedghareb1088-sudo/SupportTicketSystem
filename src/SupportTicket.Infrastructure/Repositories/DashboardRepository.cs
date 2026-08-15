using Microsoft.EntityFrameworkCore;
using SupportTicket.Application.Abstractions.Persistence.Repositories;
using SupportTicket.Domain.Enums;
using SupportTicket.Infrastructure.Persistence;

namespace SupportTicket.Infrastructure.Repositories;

public sealed class DashboardRepository(
    AppDbContext context)
    : IDashboardRepository
{
    public Task<int> GetTotalTicketsAsync(
        CancellationToken cancellationToken = default)
    {
        return context.Tickets.CountAsync(
            cancellationToken);
    }

    public Task<int> GetTicketCountByStatusAsync(
        TicketStatus status,
        CancellationToken cancellationToken = default)
    {
        return context.Tickets.CountAsync(
            x => x.Status == status,
            cancellationToken);
    }

    public Task<int> GetOpenCriticalTicketsAsync(
        CancellationToken cancellationToken = default)
    {
        return context.Tickets.CountAsync(
            x =>
                x.Status == TicketStatus.Open &&
                x.Priority == TicketPriority.Critical,
            cancellationToken);
    }

    public async Task<double> GetAverageResolutionTimeHoursAsync(
        CancellationToken cancellationToken = default)
    {
        var resolvedTickets = await context.Tickets
            .AsNoTracking()
            .Where(x => x.ResolvedAtUtc.HasValue)
            .Select(x => new
            {
                x.CreatedAtUtc,
                ResolvedAtUtc = x.ResolvedAtUtc!.Value
            })
            .ToListAsync(cancellationToken);

        if (resolvedTickets.Count == 0)
        {
            return 0;
        }

        return resolvedTickets
            .Average(x =>
                (x.ResolvedAtUtc - x.CreatedAtUtc)
                .TotalHours);
    }

    public Task<int> GetTotalUsersAsync(
        CancellationToken cancellationToken = default)
    {
        return context.Users.CountAsync(
            cancellationToken);
    }

    public Task<int> GetUnassignedTicketsAsync(
        CancellationToken cancellationToken = default)
    {
        return context.Tickets.CountAsync(
            x => x.AssignedToUserId == null,
            cancellationToken);
    }

    public Task<int> GetAssignedTicketsAsync(
        CancellationToken cancellationToken = default)
    {
        return context.Tickets.CountAsync(
            x => x.AssignedToUserId != null,
            cancellationToken);
    }

    public Task<int> GetTicketCountByPriorityAsync(
        TicketPriority priority,
        CancellationToken cancellationToken = default)
    {
        return context.Tickets.CountAsync(
            x => x.Priority == priority,
            cancellationToken);
    }

    public async Task<IReadOnlyList<AgentWorkloadResult>>
        GetAgentWorkloadAsync(
            CancellationToken cancellationToken = default)
    {
        var agents = await context.Users
            .AsNoTracking()
            .Where(x =>
                x.Role == UserRole.SupportAgent &&
                x.IsActive)
            .Select(x => new AgentWorkloadResult(
                x.Id,
                x.FirstName + " " + x.LastName,
                context.Tickets.Count(t =>
                    t.AssignedToUserId == x.Id),
                context.Tickets.Count(t =>
                    t.AssignedToUserId == x.Id &&
                    t.Status == TicketStatus.Open),
                context.Tickets.Count(t =>
                    t.AssignedToUserId == x.Id &&
                    t.Status == TicketStatus.InProgress)))
            .ToListAsync(cancellationToken);

        return agents;
    }
}