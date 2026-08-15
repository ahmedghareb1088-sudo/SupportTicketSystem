using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.DTOs.Tickets;

public sealed record TicketActivityDto(
    Guid Id,
    Guid TicketId,
    Guid PerformedByUserId,
    TicketActivityType Type,
    string? Description,
    DateTime CreatedAtUtc);