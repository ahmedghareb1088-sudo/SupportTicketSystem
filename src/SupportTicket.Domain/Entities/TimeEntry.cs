using SupportTicket.Domain.Common;

namespace SupportTicket.Domain.Entities;

public sealed class TimeEntry : BaseEntity
{
    private TimeEntry()
    {
    }

    public TimeEntry(
        Guid ticketId,
        Guid userId,
        DateOnly workDate,
        int durationMinutes,
        string? description = null)
    {
        if (ticketId == Guid.Empty)
        {
            throw new DomainException("Ticket is required.");
        }

        if (userId == Guid.Empty)
        {
            throw new DomainException("User is required.");
        }

        if (durationMinutes <= 0)
        {
            throw new DomainException(
                "Time entry duration must be greater than zero.");
        }

        TicketId = ticketId;
        UserId = userId;
        WorkDate = workDate;
        DurationMinutes = durationMinutes;
        Description = description?.Trim();
    }

    public Guid TicketId { get; private set; }

    public Guid UserId { get; private set; }

    public DateOnly WorkDate { get; private set; }

    public int DurationMinutes { get; private set; }

    public string? Description { get; private set; }
}