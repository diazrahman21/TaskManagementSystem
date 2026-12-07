using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.DTOs.Tasks;

/// <summary>
/// Body untuk mengubah status tugas saja.
/// </summary>
public class UpdateTaskStatusRequest
{
    public TaskItemStatus Status { get; set; }
}
