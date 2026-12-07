namespace TaskManagement.Application.DTOs.Categories;

/// <summary>
/// Body untuk membuat kategori.
/// </summary>
public class CreateCategoryRequest
{
    public string Name { get; set; } = default!;
    public string? Color { get; set; }
}
