using SupportTicket.Application.DTOs.Tickets;

namespace SupportTicket.Application.Abstractions.Tickets;

public interface ITicketActivityService
{
    Task<IReadOnlyList<TicketActivityDto>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);
}