using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces.Persistence;

public interface IActivityRepository
{
    Task<int> AddAsync(int userId, ActivityItem activity, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int userId, ActivityItem activity, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int activityId, int userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ActivityItem>> GetByTaskIdAsync(int taskId, int userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ActivityItem>> GetAllByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<ActivityItem?> GetByIdAsync(int activityId, int userId, CancellationToken cancellationToken = default);
    Task<(int ActivityCount, decimal TotalHours)> GetSummaryByUserAsync(int userId, CancellationToken cancellationToken = default);
}
