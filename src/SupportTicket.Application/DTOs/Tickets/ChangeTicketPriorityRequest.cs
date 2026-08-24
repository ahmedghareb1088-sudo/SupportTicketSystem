using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.DTOs.Tickets;

public sealed record ChangeTicketPriorityRequest(
    TicketPriority Priority,
    string RowVersion);