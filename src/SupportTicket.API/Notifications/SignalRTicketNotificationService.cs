using Microsoft.AspNetCore.SignalR;
using SupportTicket.API.Hubs;
using SupportTicket.Application.Abstractions.Notifications;
using SupportTicket.Application.Abstractions.Notifications.Contracts;

namespace SupportTicket.API.Notifications;

public sealed class SignalRTicketNotificationService(
    IHubContext<TicketHub> hubContext)
    : ITicketNotificationService
{
    public async Task NotifyCommentAddedAsync(
        TicketCommentNotification notification,
        CancellationToken cancellationToken = default)
    {
        var groupName =
            TicketHub.GetTicketGroupName(notification.TicketId);

        await hubContext.Clients
            .Group(groupName)
            .SendAsync(
                "CommentAdded",
                notification,
                cancellationToken);
    }

   public async Task NotifyTicketAssignedAsync(
    TicketAssignedNotification notification,
    CancellationToken cancellationToken = default)
{
    var groupName =
        TicketHub.GetTicketGroupName(notification.TicketId);

    await hubContext.Clients
        .Group(groupName)
        .SendAsync(
            "TicketAssigned",
            notification,
            cancellationToken);

    await hubContext.Clients
        .User(notification.AssignedToUserId.ToString())
        .SendAsync(
            "TicketAssigned",
            notification,
            cancellationToken);
}
public async Task NotifyTicketUnassignedAsync(
    TicketUnassignedNotification notification,
    CancellationToken cancellationToken = default)
{
    var groupName =
        TicketHub.GetTicketGroupName(notification.TicketId);

    await hubContext.Clients
        .Group(groupName)
        .SendAsync(
            "TicketUnassigned",
            notification,
            cancellationToken);

    await hubContext.Clients
        .User(notification.PreviousAssignedToUserId.ToString())
        .SendAsync(
            "TicketUnassigned",
            notification,
            cancellationToken);
}
}