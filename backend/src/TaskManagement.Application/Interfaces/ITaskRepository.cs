using TaskManagement.Application.Common.Models;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Interfaces;

/// <summary>
/// Akses data untuk <see cref="TaskItem"/>.
/// </summary>
public interface ITaskRepository
{
    Task<PagedResult<TaskItem>> GetPagedAsync(TaskQueryParameters parameters, CancellationToken cancellationToken);

    Task<TaskItem?> GetByIdAsync(Guid id, bool trackChanges, CancellationToken cancellationToken);

    Task AddAsync(TaskItem task, CancellationToken cancellationToken);

    void Update(TaskItem task);

    void Delete(TaskItem task);

    Task SaveChangesAsync(CancellationToken cancellationToken);

    Task<int> CountAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<StatusCount>> GetStatusCountsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<PriorityCount>> GetPriorityCountsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<CategoryTaskCount>> GetCategoryTaskCountsAsync(CancellationToken cancellationToken);

    Task<int> CountOverdueAsync(DateTime utcNow, CancellationToken cancellationToken);

    Task<int> CountDueBetweenAsync(DateTime fromUtc, DateTime toUtcExclusive, CancellationToken cancellationToken);

    Task<IReadOnlyList<DailyCompletionCount>> GetCompletedCountsAsync(
        DateTime fromUtc,
        DateTime toUtcExclusive,
        CancellationToken cancellationToken);
}

public record StatusCount(TaskItemStatus Status, int Count);

public record PriorityCount(TaskPriority Priority, int Count);

public record CategoryTaskCount(Guid? CategoryId, string? CategoryName, int Count);

public record DailyCompletionCount(DateTime Date, int Count);
