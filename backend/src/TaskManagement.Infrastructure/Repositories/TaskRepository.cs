using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Common.Models;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly Persistence.AppDbContext _context;

    public TaskRepository(Persistence.AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<TaskItem>> GetPagedAsync(
        TaskQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        var page = Math.Max(1, parameters.Page);
        var pageSize = Math.Clamp(parameters.PageSize, 1, 100);

        var query = _context.Tasks
            .AsNoTracking()
            .Include(t => t.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var search = parameters.Search.Trim().ToLower();
            query = query.Where(t =>
                t.Title.ToLower().Contains(search) ||
                (t.Description != null && t.Description.ToLower().Contains(search)));
        }

        if (parameters.Status.HasValue)
        {
            query = query.Where(t => t.Status == parameters.Status.Value);
        }

        if (parameters.Priority.HasValue)
        {
            query = query.Where(t => t.Priority == parameters.Priority.Value);
        }

        if (parameters.CategoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == parameters.CategoryId.Value);
        }

        if (parameters.DueFrom.HasValue)
        {
            var dueFrom = ToUtc(parameters.DueFrom.Value).Date;
            query = query.Where(t => t.DueDate >= dueFrom);
        }

        if (parameters.DueTo.HasValue)
        {
            var dueToExclusive = ToUtc(parameters.DueTo.Value).Date.AddDays(1);
            query = query.Where(t => t.DueDate < dueToExclusive);
        }

        if (parameters.OverdueOnly)
        {
            var todayUtc = DateTime.UtcNow.Date;
            query = query.Where(t => t.DueDate < todayUtc && t.Status != TaskItemStatus.Completed);
        }

        query = ApplySorting(query, parameters.SortBy, parameters.SortDir);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TaskItem>(items, page, pageSize, totalCount);
    }

    public async Task<TaskItem?> GetByIdAsync(Guid id, bool trackChanges, CancellationToken cancellationToken)
    {
        var query = _context.Tasks
            .Include(t => t.Category)
            .AsQueryable();

        if (!trackChanges)
        {
            query = query.AsNoTracking();
        }

        return await query.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task AddAsync(TaskItem task, CancellationToken cancellationToken)
    {
        if (task.Category is not null)
        {
            _context.Entry(task.Category).State = EntityState.Unchanged;
        }

        await _context.Tasks.AddAsync(task, cancellationToken);
    }

    public void Update(TaskItem task) =>
        _context.Entry(task).State = EntityState.Modified;

    public void Delete(TaskItem task) => _context.Tasks.Remove(task);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        _context.SaveChangesAsync(cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken) =>
        _context.Tasks.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<StatusCount>> GetStatusCountsAsync(CancellationToken cancellationToken)
    {
        var rows = await _context.Tasks
            .AsNoTracking()
            .GroupBy(t => t.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return rows.Select(x => new StatusCount(x.Status, x.Count)).ToList();
    }

    public async Task<IReadOnlyList<PriorityCount>> GetPriorityCountsAsync(CancellationToken cancellationToken)
    {
        var rows = await _context.Tasks
            .AsNoTracking()
            .GroupBy(t => t.Priority)
            .Select(g => new { Priority = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return rows.Select(x => new PriorityCount(x.Priority, x.Count)).ToList();
    }

    public async Task<IReadOnlyList<CategoryTaskCount>> GetCategoryTaskCountsAsync(
        CancellationToken cancellationToken)
    {
        var rows = await _context.Tasks
            .AsNoTracking()
            .GroupBy(t => new
            {
                t.CategoryId,
                Name = t.Category != null ? t.Category.Name : null
            })
            .Select(g => new { g.Key.CategoryId, g.Key.Name, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return rows.Select(x => new CategoryTaskCount(x.CategoryId, x.Name, x.Count)).ToList();
    }

    public Task<int> CountOverdueAsync(DateTime utcNow, CancellationToken cancellationToken) =>
        _context.Tasks.CountAsync(
            t => t.DueDate < utcNow.Date && t.Status != TaskItemStatus.Completed,
            cancellationToken);

    public Task<int> CountDueBetweenAsync(
        DateTime fromUtc,
        DateTime toUtcExclusive,
        CancellationToken cancellationToken) =>
        _context.Tasks.CountAsync(
            t => t.DueDate >= fromUtc &&
                 t.DueDate < toUtcExclusive &&
                 t.Status != TaskItemStatus.Completed,
            cancellationToken);

    public async Task<IReadOnlyList<DailyCompletionCount>> GetCompletedCountsAsync(
        DateTime fromUtc,
        DateTime toUtcExclusive,
        CancellationToken cancellationToken)
    {
        var rows = await _context.Tasks
            .AsNoTracking()
            .Where(t => t.CompletedAt != null &&
                        t.CompletedAt >= fromUtc &&
                        t.CompletedAt < toUtcExclusive)
            .GroupBy(t => t.CompletedAt!.Value.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return rows.Select(x => new DailyCompletionCount(x.Date, x.Count)).ToList();
    }

    private static IQueryable<TaskItem> ApplySorting(
        IQueryable<TaskItem> query,
        string? sortBy,
        string? sortDir)
    {
        var ascending = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);

        return (sortBy?.ToLowerInvariant()) switch
        {
            "title" => ascending
                ? query.OrderBy(t => t.Title).ThenBy(t => t.Id)
                : query.OrderByDescending(t => t.Title).ThenBy(t => t.Id),
            "status" => ascending
                ? query.OrderBy(t => t.Status).ThenBy(t => t.Id)
                : query.OrderByDescending(t => t.Status).ThenBy(t => t.Id),
            "priority" => ascending
                ? query.OrderBy(t => t.Priority).ThenBy(t => t.Id)
                : query.OrderByDescending(t => t.Priority).ThenBy(t => t.Id),
            "duedate" => ascending
                ? query.OrderBy(t => t.DueDate).ThenBy(t => t.Id)
                : query.OrderByDescending(t => t.DueDate).ThenBy(t => t.Id),
            _ => ascending
                ? query.OrderBy(t => t.CreatedAt).ThenBy(t => t.Id)
                : query.OrderByDescending(t => t.CreatedAt).ThenBy(t => t.Id)
        };
    }

    private static DateTime ToUtc(DateTime value) =>
        value.Kind == DateTimeKind.Utc
            ? value
            : DateTime.SpecifyKind(value, DateTimeKind.Utc);
}
