using TaskManagement.Application.DTOs.Dashboard;

namespace TaskManagement.Application.Interfaces;

/// <summary>
/// Perhitungan statistik dashboard.
/// </summary>
public interface IDashboardService
{
    Task<DashboardStatsDto> GetStatsAsync(CancellationToken cancellationToken);
}
