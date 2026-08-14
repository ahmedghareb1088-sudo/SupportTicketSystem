namespace SupportTicket.Application.DTOs.Dashboard;

public sealed record DashboardSummaryDto(
    int TotalTickets,
    int OpenTickets,
    int InProgressTickets,
    int ResolvedTickets,
    int ClosedTickets,
    int OpenCriticalTickets,
    double AverageResolutionTimeHours,
    int TotalUsers,
    IReadOnlyList<AgentWorkloadDto> AgentWorkload,
    TicketStatisticsDto TicketStatistics,
    ChartDataDto TicketsByStatusChart);

public sealed record AgentWorkloadDto(
    Guid AgentId,
    string AgentName,
    int AssignedTickets,
    int OpenTickets,
    int InProgressTickets);

public sealed record TicketStatisticsDto(
    int TotalTickets,
    int UnassignedTickets,
    int AssignedTickets,
    int CriticalTickets,
    int HighPriorityTickets,
    int MediumPriorityTickets,
    int LowPriorityTickets);

public sealed record ChartDataDto(
    IReadOnlyList<string> Labels,
    IReadOnlyList<int> Values);