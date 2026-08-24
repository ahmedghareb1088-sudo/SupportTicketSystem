namespace SupportTicket.Application.Abstractions.Notifications.Contracts;

public sealed record TicketAssignedNotification(
    Guid TicketId,
    Guid AssignedToUserId);
