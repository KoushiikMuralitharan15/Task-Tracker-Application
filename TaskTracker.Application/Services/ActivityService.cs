using TaskTracker.Application.DTOs.Activities;
using TaskTracker.Application.Interfaces.Persistence;
using TaskTracker.Application.Interfaces.Services;
using TaskTracker.Domain.Entities;
using TaskTracker.Domain.Exceptions;

namespace TaskTracker.Application.Services;

public sealed class ActivityService : IActivityService
{
    private readonly IActivityRepository _activityRepository;
    private readonly ITaskRepository _taskRepository;

    public ActivityService(IActivityRepository activityRepository, ITaskRepository taskRepository)
    {
        _activityRepository = activityRepository;
        _taskRepository = taskRepository;
    }

    public async Task<ActivityResponseDto> CreateAsync(int userId, CreateActivityRequestDto request, CancellationToken cancellationToken = default)
    {
        TaskItem? task = await _taskRepository.GetByIdAsync(request.TaskId, userId, cancellationToken);
        if (task is null)
        {
            throw new NotFoundException($"Task {request.TaskId} was not found.");
        }

        var activity = new ActivityItem
        {
            TaskId = request.TaskId,
            Title = request.Title.Trim(),
            DescriptionField = request.DescriptionField?.Trim() ?? string.Empty,
            ActivityHours = request.ActivityHours
        };

        activity.ActivityId = await _activityRepository.AddAsync(userId, activity, cancellationToken);
        return MapToDto(activity);
    }

    public async Task UpdateAsync(int userId, int activityId, UpdateActivityRequestDto request, CancellationToken cancellationToken = default)
    {
        var activity = new ActivityItem
        {
            ActivityId = activityId,
            Title = request.Title.Trim(),
            DescriptionField = request.DescriptionField?.Trim() ?? string.Empty,
            ActivityHours = request.ActivityHours
        };

        bool updated = await _activityRepository.UpdateAsync(userId, activity, cancellationToken);
        if (!updated)
        {
            throw new NotFoundException($"Activity {activityId} was not found.");
        }
    }

    public async Task DeleteAsync(int userId, int activityId, CancellationToken cancellationToken = default)
    {
        bool deleted = await _activityRepository.DeleteAsync(activityId, userId, cancellationToken);
        if (!deleted)
        {
            throw new NotFoundException($"Activity {activityId} was not found.");
        }
    }

    public async Task<IReadOnlyList<ActivityResponseDto>> GetByTaskIdAsync(int userId, int taskId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ActivityItem> activities = await _activityRepository.GetByTaskIdAsync(taskId, userId, cancellationToken);
        return activities.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<ActivityResponseDto>> GetAllByUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ActivityItem> activities = await _activityRepository.GetAllByUserIdAsync(userId, cancellationToken);
        return activities.Select(MapToDto).ToList();
    }

    public async Task<ActivityResponseDto> GetByIdAsync(int userId, int activityId, CancellationToken cancellationToken = default)
    {
        ActivityItem? activity = await _activityRepository.GetByIdAsync(activityId, userId, cancellationToken);
        if (activity is null)
        {
            throw new NotFoundException($"Activity {activityId} was not found.");
        }

        return MapToDto(activity);
    }

    public async Task<ActivitySummaryDto> GetSummaryAsync(int userId, CancellationToken cancellationToken = default)
    {
        var (count, totalHours) = await _activityRepository.GetSummaryByUserAsync(userId, cancellationToken);
        return new ActivitySummaryDto(count, totalHours);
    }

    private static ActivityResponseDto MapToDto(ActivityItem activity) => new(
        activity.ActivityId,
        activity.TaskId,
        activity.Title,
        activity.DescriptionField,
        activity.ActivityHours);
}
