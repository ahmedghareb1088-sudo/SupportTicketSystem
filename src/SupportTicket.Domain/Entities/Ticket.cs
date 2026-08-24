using SupportTicket.Domain.Common;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Domain.Entities;

public sealed class Ticket : BaseEntity
{
    private readonly List<Comment> _comments = [];
    private readonly List<TicketActivity> _activities = [];
    private readonly List<TimeEntry> _timeEntries = [];

    private Ticket()
    {
    }

    public Ticket(
        string title,
        string description,
        TicketPriority priority,
        Guid createdByUserId)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Ticket title is required.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("Ticket description is required.");
        }

        if (createdByUserId == Guid.Empty)
        {
            throw new DomainException("Created by user is required.");
        }

        Title = title.Trim();
        Description = description.Trim();
        Priority = priority;
        Status = TicketStatus.Open;
        CreatedByUserId = createdByUserId;
    }

    public string Title { get; private set; } = null!;

    public string Description { get; private set; } = null!;

    public TicketStatus Status { get; private set; }

    public TicketPriority Priority { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public Guid? AssignedToUserId { get; private set; }

    public DateTime? ResolvedAtUtc { get; private set; }

    public DateTime? ClosedAtUtc { get; private set; }
public byte[] RowVersion { get; private set; } = [];
    public IReadOnlyCollection<Comment> Comments => _comments.AsReadOnly();

    public IReadOnlyCollection<TicketActivity> Activities => _activities.AsReadOnly();

    public IReadOnlyCollection<TimeEntry> TimeEntries => _timeEntries.AsReadOnly();

 public void AssignTo(Guid userId)
{
    if (userId == Guid.Empty)
    {
        throw new DomainException(
            "Assigned user is required.");
    }

    if (Status == TicketStatus.Closed)
    {
        throw new DomainException(
            "A closed ticket cannot be assigned.");
    }

    AssignedToUserId = userId;
    MarkAsUpdated();
}

  public void Unassign()
{
    if (Status == TicketStatus.Closed)
    {
        throw new DomainException(
            "A closed ticket cannot be unassigned.");
    }

    AssignedToUserId = null;
    MarkAsUpdated();
}

    public void ChangePriority(TicketPriority priority)
    {
        if (Status == TicketStatus.Closed)
        {
            throw new DomainException(
                "The priority of a closed ticket cannot be changed.");
        }

        Priority = priority;
        MarkAsUpdated();
    }

    public void ChangeStatus(TicketStatus newStatus)
    {
        if (Status == newStatus)
        {
            throw new DomainException(
                $"Ticket is already in {Status} status.");
        }

        if (!IsValidTransition(Status, newStatus))
        {
            throw new DomainException(
                $"Invalid ticket status transition: {Status} -> {newStatus}.");
        }

        Status = newStatus;

        if (newStatus == TicketStatus.Resolved)
        {
            ResolvedAtUtc = DateTime.UtcNow;
        }

        if (newStatus == TicketStatus.Closed)
        {
            ClosedAtUtc = DateTime.UtcNow;
        }

        MarkAsUpdated();
    }

    public void AddComment(Comment comment)
    {
        ArgumentNullException.ThrowIfNull(comment);

        _comments.Add(comment);
        MarkAsUpdated();
    }

    public void AddActivity(TicketActivity activity)
    {
        ArgumentNullException.ThrowIfNull(activity);

        _activities.Add(activity);
        MarkAsUpdated();
    }

    public void AddTimeEntry(TimeEntry timeEntry)
    {
        ArgumentNullException.ThrowIfNull(timeEntry);

        _timeEntries.Add(timeEntry);
        MarkAsUpdated();
    }

    private static bool IsValidTransition(
        TicketStatus currentStatus,
        TicketStatus newStatus)
    {
        return currentStatus switch
        {
            TicketStatus.Open =>
                newStatus == TicketStatus.InProgress,

            TicketStatus.InProgress =>
                newStatus == TicketStatus.Resolved,

            TicketStatus.Resolved =>
                newStatus == TicketStatus.Closed,

            TicketStatus.Closed =>
                false,

            _ => false
        };
    }
}