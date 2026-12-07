using TaskManagement.Application.Common.Models;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Interfaces;

/// <summary>
/// Logika bisnis untuk tugas.
/// </summary>
public interface ITaskService
{
    Task<PagedResult<TaskDto>> GetPagedAsync(TaskQueryParameters parameters, CancellationToken cancellationToken);

    Task<TaskDto> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<TaskDto> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken);

    Task<TaskDto> UpdateAsync(Guid id, UpdateTaskRequest request, CancellationToken cancellationToken);

    Task<TaskDto> UpdateStatusAsync(Guid id, UpdateTaskStatusRequest request, CancellationToken cancellationToken);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
