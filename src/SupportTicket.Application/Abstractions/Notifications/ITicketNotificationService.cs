using SupportTicket.Application.Abstractions.Notifications.Contracts;

namespace SupportTicket.Application.Abstractions.Notifications;

public interface ITicketNotificationService
{
    Task NotifyCommentAddedAsync(
        TicketCommentNotification notification,
        CancellationToken cancellationToken = default);

    Task NotifyTicketAssignedAsync(
        TicketAssignedNotification notification,
        CancellationToken cancellationToken = default);

    Task NotifyTicketUnassignedAsync(
        TicketUnassignedNotification notification,
        CancellationToken cancellationToken = default);
}