using SupportTicket.Application.DTOs.Common;
using SupportTicket.Application.DTOs.Tickets;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.Abstractions.Tickets;

public interface ITicketService
{
    Task<TicketDto> GetByIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<TicketDto>> GetAllAsync(
        TicketQueryParameters parameters,
        CancellationToken cancellationToken = default);

    Task<TicketDto> CreateAsync(
        string title,
        string description,
        TicketPriority priority,
        CancellationToken cancellationToken = default);

    Task AssignAsync(
        Guid ticketId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task UnassignAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task ChangePriorityAsync(
        Guid ticketId,
        TicketPriority priority,
        CancellationToken cancellationToken = default);

    Task ChangeStatusAsync(
        Guid ticketId,
        TicketStatus status,
        CancellationToken cancellationToken = default);
}