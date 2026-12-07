using TaskTracker.Application.DTOs.Activities;
using TaskTracker.Application.DTOs.Auth;
using TaskTracker.Application.DTOs.Tasks;

namespace TaskTracker.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}

public interface ITaskService
{
    Task<TaskResponseDto> CreateAsync(int userId, CreateTaskRequestDto request, CancellationToken cancellationToken = default);
    Task UpdateAsync(int userId, int taskId, UpdateTaskRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int userId, int taskId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskResponseDto>> GetByDateAsync(int userId, DateOnly date, CancellationToken cancellationToken = default);
    Task<TaskResponseDto> GetByIdAsync(int userId, int taskId, CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(int userId, CancellationToken cancellationToken = default);
}

public interface IActivityService
{
    Task<ActivityResponseDto> CreateAsync(int userId, CreateActivityRequestDto request, CancellationToken cancellationToken = default);
    Task UpdateAsync(int userId, int activityId, UpdateActivityRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int userId, int activityId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ActivityResponseDto>> GetByTaskIdAsync(int userId, int taskId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ActivityResponseDto>> GetAllByUserAsync(int userId, CancellationToken cancellationToken = default);
    Task<ActivityResponseDto> GetByIdAsync(int userId, int activityId, CancellationToken cancellationToken = default);
    Task<ActivitySummaryDto> GetSummaryAsync(int userId, CancellationToken cancellationToken = default);
}
