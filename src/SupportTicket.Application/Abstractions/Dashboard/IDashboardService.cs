using SupportTicket.Application.DTOs.Dashboard;

namespace SupportTicket.Application.Abstractions.Dashboard;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken = default);
}