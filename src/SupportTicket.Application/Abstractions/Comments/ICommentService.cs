using SupportTicket.Application.DTOs.Comments;

namespace SupportTicket.Application.Abstractions.Comments;

public interface ICommentService
{
    Task<CommentDto> AddAsync(
        Guid ticketId,
        string content,
        CancellationToken cancellationToken = default);

    Task<CommentDto> GetByIdAsync(
        Guid commentId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CommentDto>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<CommentDto> EditAsync(
        Guid commentId,
        string content,
        CancellationToken cancellationToken = default);
}