using SupportTicket.Domain.Common;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Domain.Entities;

public sealed class TicketActivity : BaseEntity
{
    private TicketActivity()
    {
    }

    public TicketActivity(
        Guid ticketId,
        Guid performedByUserId,
        TicketActivityType type,
        string? description = null)
    {
        if (ticketId == Guid.Empty)
        {
            throw new DomainException("Ticket is required.");
        }

        if (performedByUserId == Guid.Empty)
        {
            throw new DomainException("Performing user is required.");
        }

        TicketId = ticketId;
        PerformedByUserId = performedByUserId;
        Type = type;
        Description = description?.Trim();
    }

    public Guid TicketId { get; private set; }

    public Guid PerformedByUserId { get; private set; }

    public TicketActivityType Type { get; private set; }

    public string? Description { get; private set; }
}