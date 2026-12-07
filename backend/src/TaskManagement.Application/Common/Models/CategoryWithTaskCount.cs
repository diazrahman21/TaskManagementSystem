using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Common.Models;

/// <summary>
/// Kategori beserta jumlah tugas yang memakainya.
/// </summary>
public record CategoryWithTaskCount(Category Category, int TaskCount);
