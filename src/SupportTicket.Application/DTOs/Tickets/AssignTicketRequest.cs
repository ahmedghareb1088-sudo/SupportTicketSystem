namespace SupportTicket.Application.DTOs.Tickets;

public sealed record AssignTicketRequest(
    Guid UserId,

	string RowVersion);