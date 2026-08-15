using Microsoft.EntityFrameworkCore;
using SupportTicket.Application.Abstractions.Persistence.Repositories;
using SupportTicket.Domain.Entities;
using SupportTicket.Infrastructure.Persistence;

namespace SupportTicket.Infrastructure.Repositories;

public sealed class TimeEntryRepository(AppDbContext context) : ITimeEntryRepository
{
    public async Task<IReadOnlyList<TimeEntry>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        return await context.TimeEntries
            .AsNoTracking()
            .Where(x => x.TicketId == ticketId)
            .OrderBy(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<int> GetTotalMinutesByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        return context.TimeEntries
            .Where(x => x.TicketId == ticketId)
            .SumAsync(x => x.DurationMinutes, cancellationToken);
    }

    public async Task AddAsync(
        TimeEntry timeEntry,
        CancellationToken cancellationToken = default)
    {
        await context.TimeEntries.AddAsync(timeEntry, cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}