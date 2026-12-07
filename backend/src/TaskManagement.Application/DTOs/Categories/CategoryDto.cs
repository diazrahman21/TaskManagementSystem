namespace TaskManagement.Application.DTOs.Categories;

/// <summary>
/// Representasi kategori yang dikirim ke client.
/// </summary>
public class CategoryDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = default!;
    public string? Color { get; init; }

    /// <summary>Jumlah tugas yang memakai kategori ini.</summary>
    public int TaskCount { get; init; }

    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
