using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Common.Models;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly Persistence.AppDbContext _context;

    public CategoryRepository(Persistence.AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CategoryWithTaskCount>> GetAllAsync(CancellationToken cancellationToken)
    {
        var rows = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new { Category = c, TaskCount = c.Tasks.Count })
            .ToListAsync(cancellationToken);

        return rows.Select(x => new CategoryWithTaskCount(x.Category, x.TaskCount)).ToList();
    }

    public async Task<Category?> GetByIdAsync(Guid id, bool trackChanges, CancellationToken cancellationToken)
    {
        var query = _context.Categories.AsQueryable();

        if (!trackChanges)
        {
            query = query.AsNoTracking();
        }

        return await query.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public Task<bool> ExistsByNameAsync(string name, Guid? excludeId, CancellationToken cancellationToken)
    {
        var normalized = name.Trim().ToLower();

        return _context.Categories.AnyAsync(
            c => c.Name.ToLower() == normalized && (excludeId == null || c.Id != excludeId),
            cancellationToken);
    }

    public Task<int> CountTasksAsync(Guid categoryId, CancellationToken cancellationToken) =>
        _context.Tasks.CountAsync(t => t.CategoryId == categoryId, cancellationToken);

    public async Task AddAsync(Category category, CancellationToken cancellationToken)
    {
        await _context.Categories.AddAsync(category, cancellationToken);
    }

    public void Update(Category category) => _context.Categories.Update(category);

    public void Delete(Category category) => _context.Categories.Remove(category);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        _context.SaveChangesAsync(cancellationToken);
}
