using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace SupportTicket.API.Hubs;

[Authorize]
public class TicketHub : Hub
{
    public async Task JoinTicketGroup(Guid ticketId)
    {
        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            GetTicketGroupName(ticketId));
    }

    public async Task LeaveTicketGroup(Guid ticketId)
    {
        await Groups.RemoveFromGroupAsync(
            Context.ConnectionId,
            GetTicketGroupName(ticketId));
    }

    public static string GetTicketGroupName(Guid ticketId)
    {
        return $"ticket-{ticketId}";
    }
}