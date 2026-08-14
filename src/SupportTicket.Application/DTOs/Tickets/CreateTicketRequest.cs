using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.DTOs.Tickets;

public sealed record CreateTicketRequest(
    string Title,
    string Description,
    TicketPriority Priority);