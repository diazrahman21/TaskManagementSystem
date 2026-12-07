using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.DTOs.Tasks;

/// <summary>
/// Parameter query untuk daftar tugas (search, filter, sorting, paging).
/// </summary>
public class TaskQueryParameters
{
    public string? Search { get; set; }
    public TaskItemStatus? Status { get; set; }
    public TaskPriority? Priority { get; set; }
    public Guid? CategoryId { get; set; }
    public DateTime? DueFrom { get; set; }
    public DateTime? DueTo { get; set; }
    public bool OverdueOnly { get; set; }
    public string SortBy { get; set; } = "createdAt";
    public string SortDir { get; set; } = "desc";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
