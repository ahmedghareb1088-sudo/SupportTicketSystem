using SupportTicket.Domain.Entities;

namespace SupportTicket.Application.Abstractions.Persistence.Repositories;

public interface ICommentRepository
{
    Task<Comment?> GetByIdAsync(
        Guid commentId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Comment>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Comment comment,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}