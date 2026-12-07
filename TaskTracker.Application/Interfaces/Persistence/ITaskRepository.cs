using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces.Persistence;

public interface ITaskRepository
{
    Task<int> AddAsync(TaskItem task, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(TaskItem task, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int taskId, int userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskItem>> GetByDateAsync(DateOnly date, int userId, CancellationToken cancellationToken = default);
    Task<TaskItem?> GetByIdAsync(int taskId, int userId, CancellationToken cancellationToken = default);
    Task<int> CountByUserAsync(int userId, CancellationToken cancellationToken = default);
}
