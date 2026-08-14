namespace SupportTicket.Application.DTOs.Tickets;

public sealed record TicketDto(
    Guid Id,
    string Title,
    string Description,
    int Status,
    int Priority,
    Guid CreatedByUserId,
    Guid? AssignedToUserId,
    DateTime? ResolvedAtUtc,
    DateTime? ClosedAtUtc,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);