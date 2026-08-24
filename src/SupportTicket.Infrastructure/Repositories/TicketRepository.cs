using Microsoft.EntityFrameworkCore;
using SupportTicket.Application.Abstractions.Persistence.Repositories;
using SupportTicket.Application.DTOs.Tickets;
using SupportTicket.Domain.Entities;
using SupportTicket.Infrastructure.Persistence;
using SupportTicket.Application.Exceptions;

namespace SupportTicket.Infrastructure.Repositories;

public sealed class TicketRepository(AppDbContext context)
    : ITicketRepository
{
    public async Task<Ticket?> GetByIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        return await context.Tickets
            .AsSplitQuery()
            .Include(x => x.Comments)
            .Include(x => x.Activities)
            .Include(x => x.TimeEntries)
            .FirstOrDefaultAsync(
                x => x.Id == ticketId,
                cancellationToken);
    }

public async Task<(IReadOnlyList<Ticket> Items, int TotalCount)> GetPagedAsync(
    TicketQueryParameters parameters,
    Guid? customerUserId = null,
    Guid? supportAgentUserId = null,
    CancellationToken cancellationToken = default)
    {
        IQueryable<Ticket> query = context.Tickets
            .AsNoTracking();

      // Support agent authorization filter.
if (supportAgentUserId.HasValue)
{
    query = query.Where(x =>
        x.AssignedToUserId == supportAgentUserId.Value);
}

        // Title search.
        if (!string.IsNullOrWhiteSpace(parameters.Title))
        {
            var title = parameters.Title.Trim();

            query = query.Where(x =>
                x.Title.Contains(title));
        }

        // Description search.
        if (!string.IsNullOrWhiteSpace(parameters.Description))
        {
            var description = parameters.Description.Trim();

            query = query.Where(x =>
                x.Description.Contains(description));
        }

        // Status filter.
        if (parameters.Status.HasValue)
        {
            query = query.Where(x =>
                x.Status == parameters.Status.Value);
        }

        // Priority filter.
        if (parameters.Priority.HasValue)
        {
            query = query.Where(x =>
                x.Priority == parameters.Priority.Value);
        }

        // Assigned agent filter.
        if (parameters.AssignedAgent.HasValue)
        {
            query = query.Where(x =>
                x.AssignedToUserId ==
                parameters.AssignedAgent.Value);
        }

        // Customer filter.
        if (parameters.Customer.HasValue)
        {
            query = query.Where(x =>
                x.CreatedByUserId ==
                parameters.Customer.Value);
        }

        // Sorting.
        query = ApplySorting(
            query,
            parameters.SortBy,
            parameters.SortDescending);

        // Count AFTER filtering but BEFORE pagination.
        var totalCount = await query.CountAsync(
            cancellationToken);

        var items = await query
            .Skip((parameters.Page - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(
        Ticket ticket,
        CancellationToken cancellationToken = default)
    {
        await context.Tickets.AddAsync(
            ticket,
            cancellationToken);
    }
public void SetOriginalRowVersion(
    Ticket ticket,
    byte[] rowVersion)
{
    context.Entry(ticket)
        .Property(x => x.RowVersion)
        .OriginalValue = rowVersion;
}
   public async Task SaveChangesAsync(
    CancellationToken cancellationToken = default)
{
    try
    {
        await context.SaveChangesAsync(
            cancellationToken);
    }
    catch (DbUpdateConcurrencyException)
    {
        throw new TicketConcurrencyException();
    }
}
public Task<(IReadOnlyList<Ticket> Items, int TotalCount)> GetPagedAsync(
    TicketQueryParameters parameters,
    Guid? customerUserId = null,
    CancellationToken cancellationToken = default)
{
    return GetPagedAsync(
        parameters,
        customerUserId,
        null,
        cancellationToken);
}
    private static IQueryable<Ticket> ApplySorting(
        IQueryable<Ticket> query,
        string sortBy,
        bool descending)
    {
        return sortBy.Trim().ToLowerInvariant() switch
        {
            "createdat" => descending
                ? query.OrderByDescending(x => x.CreatedAtUtc)
                : query.OrderBy(x => x.CreatedAtUtc),

            "priority" => descending
                ? query.OrderByDescending(x => x.Priority)
                : query.OrderBy(x => x.Priority),

            "status" => descending
                ? query.OrderByDescending(x => x.Status)
                : query.OrderBy(x => x.Status),

            _ => throw new ArgumentException(
                "Invalid sortBy value. " +
                "Allowed values: createdAt, priority, status.")
        };
    }
}