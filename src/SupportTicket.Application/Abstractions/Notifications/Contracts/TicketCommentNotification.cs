namespace SupportTicket.Application.Abstractions.Notifications.Contracts;

public sealed record TicketCommentNotification(
    Guid CommentId,
    Guid TicketId,
    Guid AuthorId,
    string Content,
    DateTime CreatedAtUtc);