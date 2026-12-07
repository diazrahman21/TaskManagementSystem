using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.Common.Mappings;
using TaskManagement.Application.DTOs.Categories;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categories;
    private readonly TimeProvider _timeProvider;

    public CategoryService(ICategoryRepository categories, TimeProvider timeProvider)
    {
        _categories = categories;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var categories = await _categories.GetAllAsync(cancellationToken);
        return categories
            .Select(item => item.Category.ToDto(item.TaskCount))
            .ToList();
    }

    public async Task<CategoryDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var category = await GetCategoryOrThrowAsync(id, trackChanges: false, cancellationToken);
        var taskCount = await _categories.CountTasksAsync(id, cancellationToken);
        return category.ToDto(taskCount);
    }

    public async Task<CategoryDto> CreateAsync(
        CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        if (await _categories.ExistsByNameAsync(name, excludeId: null, cancellationToken))
        {
            throw new ConflictException($"Kategori dengan nama '{name}' sudah ada.");
        }

        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = name,
            Color = NormalizeColor(request.Color),
            CreatedAt = _timeProvider.GetUtcNow().UtcDateTime
        };

        await _categories.AddAsync(category, cancellationToken);
        await _categories.SaveChangesAsync(cancellationToken);

        return category.ToDto();
    }

    public async Task<CategoryDto> UpdateAsync(
        Guid id,
        UpdateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var category = await GetCategoryOrThrowAsync(id, trackChanges: true, cancellationToken);
        var name = request.Name.Trim();

        if (await _categories.ExistsByNameAsync(name, id, cancellationToken))
        {
            throw new ConflictException($"Kategori dengan nama '{name}' sudah ada.");
        }

        category.Name = name;
        category.Color = NormalizeColor(request.Color);

        _categories.Update(category);
        await _categories.SaveChangesAsync(cancellationToken);

        var taskCount = await _categories.CountTasksAsync(id, cancellationToken);
        return category.ToDto(taskCount);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var category = await GetCategoryOrThrowAsync(id, trackChanges: true, cancellationToken);
        var taskCount = await _categories.CountTasksAsync(id, cancellationToken);

        if (taskCount > 0)
        {
            throw new ConflictException(
                $"Kategori '{category.Name}' masih digunakan oleh {taskCount} tugas sehingga tidak dapat dihapus.");
        }

        _categories.Delete(category);
        await _categories.SaveChangesAsync(cancellationToken);
    }

    private async Task<Category> GetCategoryOrThrowAsync(
        Guid id,
        bool trackChanges,
        CancellationToken cancellationToken)
    {
        var category = await _categories.GetByIdAsync(id, trackChanges, cancellationToken);
        if (category is null)
        {
            throw new NotFoundException("Kategori", id);
        }

        return category;
    }

    private static string? NormalizeColor(string? color) =>
        string.IsNullOrWhiteSpace(color) ? null : color.Trim();
}
