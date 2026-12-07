using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Application.DTOs.Categories;
using TaskManagement.Application.DTOs.Tasks;

namespace TaskManagement.Application.Common.Mappings;

/// <summary>
/// Mapping manual entity ke DTO. Dipilih dibanding AutoMapper agar dependency
/// tetap ringan dan mudah ditelusuri.
/// </summary>
public static class MappingProfile
{
    public static CategoryDto ToDto(this Category category, int taskCount = 0) =>
        new()
        {
            Id = category.Id,
            Name = category.Name,
            Color = category.Color,
            TaskCount = taskCount,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };

    public static TaskDto ToDto(this TaskItem task, DateTime utcNow) =>
        new()
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            DueDate = task.DueDate,
            CompletedAt = task.CompletedAt,
            IsOverdue = task.IsOverdue(utcNow),
            Category = task.Category is null ? null : task.Category.ToDto(),
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };

    /// <summary>
    /// Menetapkan <see cref="TaskItem.CompletedAt"/> secara konsisten mengikuti status.
    /// </summary>
    public static void ApplyStatus(this TaskItem task, TaskItemStatus status, DateTime utcNow)
    {
        task.Status = status;
        task.CompletedAt = status == TaskItemStatus.Completed
            ? task.CompletedAt ?? utcNow
            : null;
    }
}
