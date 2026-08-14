using SupportTicket.Application.DTOs.Tickets;
using SupportTicket.Domain.Entities;

namespace SupportTicket.Application.Abstractions.Persistence.Repositories;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Ticket> Items, int TotalCount)> GetPagedAsync(
        TicketQueryParameters parameters,
        Guid? customerUserId = null,
        Guid? supportAgentUserId = null,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Ticket> Items, int TotalCount)> GetPagedAsync(
        TicketQueryParameters parameters,
        Guid? customerUserId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Ticket ticket,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}