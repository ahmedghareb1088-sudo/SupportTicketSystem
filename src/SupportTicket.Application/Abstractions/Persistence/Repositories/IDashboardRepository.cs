using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.Abstractions.Persistence.Repositories;

public interface IDashboardRepository
{
    Task<int> GetTotalTicketsAsync(
        CancellationToken cancellationToken = default);

    Task<int> GetTicketCountByStatusAsync(
        TicketStatus status,
        CancellationToken cancellationToken = default);

    Task<int> GetOpenCriticalTicketsAsync(
        CancellationToken cancellationToken = default);

    Task<double> GetAverageResolutionTimeHoursAsync(
        CancellationToken cancellationToken = default);

    Task<int> GetTotalUsersAsync(
        CancellationToken cancellationToken = default);

    Task<int> GetUnassignedTicketsAsync(
        CancellationToken cancellationToken = default);

    Task<int> GetAssignedTicketsAsync(
        CancellationToken cancellationToken = default);

    Task<int> GetTicketCountByPriorityAsync(
        TicketPriority priority,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AgentWorkloadResult>> GetAgentWorkloadAsync(
        CancellationToken cancellationToken = default);
}

public sealed record AgentWorkloadResult(
    Guid AgentId,
    string AgentName,
    int AssignedTickets,
    int OpenTickets,
    int InProgressTickets);