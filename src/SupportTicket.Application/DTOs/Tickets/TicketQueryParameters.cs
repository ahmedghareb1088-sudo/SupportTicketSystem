using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.DTOs.Tickets;

public sealed record TicketQueryParameters
{
    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 20;

    public string? Title { get; init; }

    public string? Description { get; init; }

    public TicketStatus? Status { get; init; }

    public TicketPriority? Priority { get; init; }

    public Guid? AssignedAgent { get; init; }

    public Guid? Customer { get; init; }

    public string SortBy { get; init; } = "createdAt";

    public bool SortDescending { get; init; } = true;
}