namespace TaskManagement.Domain.Entities;

/// <summary>
/// Kategori yang dapat dipakai untuk mengelompokkan tugas.
/// </summary>
public class Category : BaseEntity
{
    public string Name { get; set; } = default!;

    /// <summary>Warna hex, contoh: "#3B82F6".</summary>
    public string? Color { get; set; }

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
