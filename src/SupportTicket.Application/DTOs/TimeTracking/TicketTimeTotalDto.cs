namespace SupportTicket.Application.DTOs.TimeTracking;

public sealed record TicketTimeTotalDto(
    Guid TicketId,
    int TotalMinutes);