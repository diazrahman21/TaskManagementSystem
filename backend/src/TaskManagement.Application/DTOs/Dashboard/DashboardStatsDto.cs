namespace TaskManagement.Application.DTOs.Dashboard;

/// <summary>
/// Statistik ringkas untuk halaman dashboard.
/// </summary>
public class DashboardStatsDto
{
    public int TotalTasks { get; init; }
    public StatusBreakdownDto ByStatus { get; init; } = new();
    public PriorityBreakdownDto ByPriority { get; init; } = new();
    public int OverdueCount { get; init; }
    public int DueTodayCount { get; init; }
    public int DueThisWeekCount { get; init; }
    public double CompletionRate { get; init; }
    public IReadOnlyList<CategoryCountDto> ByCategory { get; init; } = Array.Empty<CategoryCountDto>();
    public IReadOnlyList<DailyCountDto> CompletedLast7Days { get; init; } = Array.Empty<DailyCountDto>();
}

public class StatusBreakdownDto
{
    public int Todo { get; init; }
    public int InProgress { get; init; }
    public int Completed { get; init; }
}

public class PriorityBreakdownDto
{
    public int Low { get; init; }
    public int Medium { get; init; }
    public int High { get; init; }
}

public class CategoryCountDto
{
    public Guid? CategoryId { get; init; }
    public string Name { get; init; } = default!;
    public int Count { get; init; }
}

public class DailyCountDto
{
    /// <summary>Tanggal dalam format yyyy-MM-dd (UTC).</summary>
    public string Date { get; init; } = default!;
    public int Count { get; init; }
}
