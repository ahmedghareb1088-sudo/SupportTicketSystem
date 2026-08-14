using SupportTicket.Application.DTOs.TimeTracking;

namespace SupportTicket.Application.Abstractions.TimeTracking;

public interface ITimeTrackingService
{
    Task<TimeEntryDto> AddAsync(
        Guid ticketId,
        DateOnly workDate,
        int durationMinutes,
        string? description,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TimeEntryDto>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<int> GetTotalMinutesAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);
}