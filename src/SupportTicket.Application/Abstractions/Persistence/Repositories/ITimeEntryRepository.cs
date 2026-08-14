using SupportTicket.Domain.Entities;

namespace SupportTicket.Application.Abstractions.Persistence.Repositories;

public interface ITimeEntryRepository
{
    Task<IReadOnlyList<TimeEntry>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<int> GetTotalMinutesByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        TimeEntry timeEntry,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}