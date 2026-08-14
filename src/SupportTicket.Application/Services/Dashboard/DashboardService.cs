using SupportTicket.Application.Abstractions.Dashboard;
using SupportTicket.Application.Abstractions.Persistence.Repositories;
using SupportTicket.Application.DTOs.Dashboard;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.Services.Dashboard;

public sealed class DashboardService(
    IDashboardRepository dashboardRepository)
    : IDashboardService
{
   public async Task<DashboardSummaryDto> GetSummaryAsync(
    CancellationToken cancellationToken = default)
{
    var totalTickets =
        await dashboardRepository.GetTotalTicketsAsync(
            cancellationToken);

    var openTickets =
        await dashboardRepository.GetTicketCountByStatusAsync(
            TicketStatus.Open,
            cancellationToken);

    var inProgressTickets =
        await dashboardRepository.GetTicketCountByStatusAsync(
            TicketStatus.InProgress,
            cancellationToken);

    var resolvedTickets =
        await dashboardRepository.GetTicketCountByStatusAsync(
            TicketStatus.Resolved,
            cancellationToken);

    var closedTickets =
        await dashboardRepository.GetTicketCountByStatusAsync(
            TicketStatus.Closed,
            cancellationToken);

    var openCriticalTickets =
        await dashboardRepository.GetOpenCriticalTicketsAsync(
            cancellationToken);

    var averageResolutionTime =
        await dashboardRepository.GetAverageResolutionTimeHoursAsync(
            cancellationToken);

    var totalUsers =
        await dashboardRepository.GetTotalUsersAsync(
            cancellationToken);

    var unassignedTickets =
        await dashboardRepository.GetUnassignedTicketsAsync(
            cancellationToken);

    var assignedTickets =
        await dashboardRepository.GetAssignedTicketsAsync(
            cancellationToken);

    var criticalTickets =
        await dashboardRepository.GetTicketCountByPriorityAsync(
            TicketPriority.Critical,
            cancellationToken);

    var highPriorityTickets =
        await dashboardRepository.GetTicketCountByPriorityAsync(
            TicketPriority.High,
            cancellationToken);

    var mediumPriorityTickets =
        await dashboardRepository.GetTicketCountByPriorityAsync(
            TicketPriority.Medium,
            cancellationToken);

    var lowPriorityTickets =
        await dashboardRepository.GetTicketCountByPriorityAsync(
            TicketPriority.Low,
            cancellationToken);

    var workload =
        await dashboardRepository.GetAgentWorkloadAsync(
            cancellationToken);

    var agentWorkload = workload
        .Select(x => new AgentWorkloadDto(
            x.AgentId,
            x.AgentName,
            x.AssignedTickets,
            x.OpenTickets,
            x.InProgressTickets))
        .ToList();

    var ticketStatistics = new TicketStatisticsDto(
        totalTickets,
        unassignedTickets,
        assignedTickets,
        criticalTickets,
        highPriorityTickets,
        mediumPriorityTickets,
        lowPriorityTickets);

    var ticketsByStatusChart = new ChartDataDto(
        [
            nameof(TicketStatus.Open),
            nameof(TicketStatus.InProgress),
            nameof(TicketStatus.Resolved),
            nameof(TicketStatus.Closed)
        ],
        [
            openTickets,
            inProgressTickets,
            resolvedTickets,
            closedTickets
        ]);

    return new DashboardSummaryDto(
        totalTickets,
        openTickets,
        inProgressTickets,
        resolvedTickets,
        closedTickets,
        openCriticalTickets,
        averageResolutionTime,
        totalUsers,
        agentWorkload,
        ticketStatistics,
        ticketsByStatusChart);
}
}