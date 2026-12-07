using TaskManagement.Application.Common.Models;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Interfaces;

/// <summary>
/// Akses data untuk <see cref="Category"/>.
/// </summary>
public interface ICategoryRepository
{
    Task<IReadOnlyList<CategoryWithTaskCount>> GetAllAsync(CancellationToken cancellationToken);

    Task<Category?> GetByIdAsync(Guid id, bool trackChanges, CancellationToken cancellationToken);

    Task<bool> ExistsByNameAsync(string name, Guid? excludeId, CancellationToken cancellationToken);

    Task<int> CountTasksAsync(Guid categoryId, CancellationToken cancellationToken);

    Task AddAsync(Category category, CancellationToken cancellationToken);

    void Update(Category category);

    void Delete(Category category);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
