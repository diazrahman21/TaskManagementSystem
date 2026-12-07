using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.DTOs.Tasks;

/// <summary>
/// Body untuk memperbarui seluruh data tugas.
/// </summary>
public class UpdateTaskRequest
{
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public Guid? CategoryId { get; set; }

    /// <summary>Opsional: bila diisi, status ikut diperbarui.</summary>
    public TaskItemStatus? Status { get; set; }
}
