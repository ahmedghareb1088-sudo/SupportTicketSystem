using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.DTOs.Tickets;

public sealed record ChangeTicketStatusRequest(
	TicketStatus Status,
	string RowVersion);