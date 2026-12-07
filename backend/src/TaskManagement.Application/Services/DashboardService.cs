using System.Globalization;
using TaskManagement.Application.DTOs.Dashboard;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Services;

public class DashboardService : IDashboardService
{
    private const int CompletedHistoryDays = 7;

    private readonly ITaskRepository _tasks;
    private readonly TimeProvider _timeProvider;

    public DashboardService(ITaskRepository tasks, TimeProvider timeProvider)
    {
        _tasks = tasks;
        _timeProvider = timeProvider;
    }

    public async Task<DashboardStatsDto> GetStatsAsync(CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var today = now.Date;

        var totalTasks = await _tasks.CountAsync(cancellationToken);
        var statusCounts = await _tasks.GetStatusCountsAsync(cancellationToken);
        var priorityCounts = await _tasks.GetPriorityCountsAsync(cancellationToken);
        var categoryCounts = await _tasks.GetCategoryTaskCountsAsync(cancellationToken);
        var overdueCount = await _tasks.CountOverdueAsync(now, cancellationToken);
        var dueTodayCount = await _tasks.CountDueBetweenAsync(today, today.AddDays(1), cancellationToken);
        var dueThisWeekCount = await _tasks.CountDueBetweenAsync(today, today.AddDays(7), cancellationToken);

        var historyFrom = today.AddDays(-(CompletedHistoryDays - 1));
        var completedCounts = await _tasks.GetCompletedCountsAsync(
            historyFrom,
            today.AddDays(1),
            cancellationToken);

        var byStatus = statusCounts.ToDictionary(x => x.Status, x => x.Count);
        var byPriority = priorityCounts.ToDictionary(x => x.Priority, x => x.Count);
        var completed = byStatus.GetValueOrDefault(TaskItemStatus.Completed);

        return new DashboardStatsDto
        {
            TotalTasks = totalTasks,
            ByStatus = new StatusBreakdownDto
            {
                Todo = byStatus.GetValueOrDefault(TaskItemStatus.Todo),
                InProgress = byStatus.GetValueOrDefault(TaskItemStatus.InProgress),
                Completed = completed
            },
            ByPriority = new PriorityBreakdownDto
            {
                Low = byPriority.GetValueOrDefault(TaskPriority.Low),
                Medium = byPriority.GetValueOrDefault(TaskPriority.Medium),
                High = byPriority.GetValueOrDefault(TaskPriority.High)
            },
            OverdueCount = overdueCount,
            DueTodayCount = dueTodayCount,
            DueThisWeekCount = dueThisWeekCount,
            CompletionRate = totalTasks == 0
                ? 0
                : Math.Round(completed * 100d / totalTasks, 2),
            ByCategory = categoryCounts
                .Select(x => new CategoryCountDto
                {
                    CategoryId = x.CategoryId,
                    Name = x.CategoryName ?? "Tanpa Kategori",
                    Count = x.Count
                })
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.Name)
                .ToList(),
            CompletedLast7Days = BuildCompletionHistory(completedCounts, historyFrom)
        };
    }

    private static IReadOnlyList<DailyCountDto> BuildCompletionHistory(
        IReadOnlyList<DailyCompletionCount> counts,
        DateTime fromDate)
    {
        var byDate = counts
            .GroupBy(x => x.Date.Date)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Count));

        return Enumerable.Range(0, CompletedHistoryDays)
            .Select(offset => fromDate.AddDays(offset))
            .Select(date => new DailyCountDto
            {
                Date = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Count = byDate.GetValueOrDefault(date)
            })
            .ToList();
    }
}
