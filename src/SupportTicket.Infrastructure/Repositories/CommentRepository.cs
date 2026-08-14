using Microsoft.EntityFrameworkCore;
using SupportTicket.Application.Abstractions.Persistence.Repositories;
using SupportTicket.Domain.Entities;
using SupportTicket.Infrastructure.Persistence;

namespace SupportTicket.Infrastructure.Repositories;

public sealed class CommentRepository(AppDbContext context) : ICommentRepository
{
    public async Task<Comment?> GetByIdAsync(
        Guid commentId,
        CancellationToken cancellationToken = default)
    {
        return await context.Comments
            .FirstOrDefaultAsync(
                x => x.Id == commentId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Comment>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        return await context.Comments
            .AsNoTracking()
            .Where(x => x.TicketId == ticketId)
            .OrderBy(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Comment comment,
        CancellationToken cancellationToken = default)
    {
        await context.Comments.AddAsync(comment, cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}