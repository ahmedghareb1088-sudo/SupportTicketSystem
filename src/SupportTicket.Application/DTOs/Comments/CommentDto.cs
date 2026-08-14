namespace SupportTicket.Application.DTOs.Comments;

public sealed record CommentDto(
    Guid Id,
    Guid TicketId,
    Guid AuthorId,
    string Content,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);