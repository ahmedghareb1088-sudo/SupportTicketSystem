namespace SupportTicket.Application.DTOs.TimeTracking;

public sealed record TimeEntryDto(
    Guid Id,
    Guid TicketId,
    Guid UserId,
    DateOnly WorkDate,
    int DurationMinutes,
    string? Description,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);