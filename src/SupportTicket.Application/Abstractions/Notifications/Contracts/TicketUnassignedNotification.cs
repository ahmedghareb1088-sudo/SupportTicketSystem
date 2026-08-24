namespace SupportTicket.Application.Abstractions.Notifications.Contracts;

public sealed record TicketUnassignedNotification(
    Guid TicketId,
    Guid PreviousAssignedToUserId);