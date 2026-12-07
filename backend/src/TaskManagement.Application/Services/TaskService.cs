using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.Common.Mappings;
using TaskManagement.Application.Common.Models;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _tasks;
    private readonly ICategoryRepository _categories;
    private readonly TimeProvider _timeProvider;

    public TaskService(ITaskRepository tasks, ICategoryRepository categories, TimeProvider timeProvider)
    {
        _tasks = tasks;
        _categories = categories;
        _timeProvider = timeProvider;
    }

    private DateTime UtcNow => _timeProvider.GetUtcNow().UtcDateTime;

    public async Task<PagedResult<TaskDto>> GetPagedAsync(
        TaskQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        var page = await _tasks.GetPagedAsync(parameters, cancellationToken);
        var now = UtcNow;
        return page.Map(task => task.ToDto(now));
    }

    public async Task<TaskDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var task = await GetTaskOrThrowAsync(id, trackChanges: false, cancellationToken);
        return task.ToDto(UtcNow);
    }

    public async Task<TaskDto> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken)
    {
        var now = UtcNow;
        var category = await ResolveCategoryAsync(request.CategoryId, trackChanges: false, cancellationToken);

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = NormalizeText(request.Description),
            Priority = request.Priority,
            DueDate = NormalizeToUtc(request.DueDate),
            CategoryId = category?.Id,
            Category = category,
            CreatedAt = now
        };

        await _tasks.AddAsync(task, cancellationToken);
        await _tasks.SaveChangesAsync(cancellationToken);

        return task.ToDto(now);
    }

    public async Task<TaskDto> UpdateAsync(
        Guid id,
        UpdateTaskRequest request,
        CancellationToken cancellationToken)
    {
        var task = await GetTaskOrThrowAsync(id, trackChanges: true, cancellationToken);
        var category = await ResolveCategoryAsync(request.CategoryId, trackChanges: true, cancellationToken);
        var now = UtcNow;

        task.Title = request.Title.Trim();
        task.Description = NormalizeText(request.Description);
        task.Priority = request.Priority;
        task.DueDate = NormalizeToUtc(request.DueDate);
        task.CategoryId = category?.Id;
        task.Category = category;

        if (request.Status.HasValue)
        {
            task.ApplyStatus(request.Status.Value, now);
        }

        _tasks.Update(task);
        await _tasks.SaveChangesAsync(cancellationToken);

        return task.ToDto(now);
    }

    public async Task<TaskDto> UpdateStatusAsync(
        Guid id,
        UpdateTaskStatusRequest request,
        CancellationToken cancellationToken)
    {
        var task = await GetTaskOrThrowAsync(id, trackChanges: true, cancellationToken);
        var now = UtcNow;

        if (task.Status == request.Status)
        {
            return task.ToDto(now);
        }

        task.ApplyStatus(request.Status, now);
        _tasks.Update(task);
        await _tasks.SaveChangesAsync(cancellationToken);

        return task.ToDto(now);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var task = await GetTaskOrThrowAsync(id, trackChanges: true, cancellationToken);
        _tasks.Delete(task);
        await _tasks.SaveChangesAsync(cancellationToken);
    }

    private async Task<TaskItem> GetTaskOrThrowAsync(
        Guid id,
        bool trackChanges,
        CancellationToken cancellationToken)
    {
        var task = await _tasks.GetByIdAsync(id, trackChanges, cancellationToken);
        if (task is null)
        {
            throw new NotFoundException("Tugas", id);
        }

        return task;
    }

    private async Task<Category?> ResolveCategoryAsync(
        Guid? categoryId,
        bool trackChanges,
        CancellationToken cancellationToken)
    {
        if (categoryId is null)
        {
            return null;
        }

        return await _categories.GetByIdAsync(categoryId.Value, trackChanges, cancellationToken)
            ?? throw new ValidationException("categoryId", "Kategori tidak ditemukan.");
    }

    private static string? NormalizeText(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static DateTime? NormalizeToUtc(DateTime? value) => value?.ToUniversalTime();
}
