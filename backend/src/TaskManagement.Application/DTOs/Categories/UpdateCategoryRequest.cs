namespace TaskManagement.Application.DTOs.Categories;

/// <summary>
/// Body untuk memperbarui kategori.
/// </summary>
public class UpdateCategoryRequest
{
    public string Name { get; set; } = default!;
    public string? Color { get; set; }
}
