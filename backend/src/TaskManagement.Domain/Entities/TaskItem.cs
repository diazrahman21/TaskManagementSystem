using TaskManagement.Domain.Enums;

namespace TaskManagement.Domain.Entities;

/// <summary>
/// Sebuah tugas. Dinamai <c>TaskItem</c> agar tidak bentrok dengan <see cref="System.Threading.Tasks.Task"/>.
/// </summary>
public class TaskItem : BaseEntity
{
    public string Title { get; set; } = default!;

    public string? Description { get; set; }

    public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public DateTime? DueDate { get; set; }

    public DateTime? CompletedAt { get; set; }

    public Guid? CategoryId { get; set; }

    public Category? Category { get; set; }

    /// <summary>
    /// Tugas overdue bila tanggal due UTC lebih awal dari hari ini dan belum selesai.
    /// </summary>
    public bool IsOverdue(DateTime utcNow) =>
        DueDate.HasValue &&
        DueDate.Value.Date < utcNow.Date &&
        Status != TaskItemStatus.Completed;
}
