using SupportTicket.Domain.Entities;

namespace SupportTicket.Application.Abstractions.Persistence.Repositories;

public interface ITicketActivityRepository
{
    Task<IReadOnlyList<TicketActivity>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        TicketActivity activity,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}