using TaskTracker.Application.DTOs.Tasks;
using TaskTracker.Application.Interfaces.Persistence;
using TaskTracker.Application.Interfaces.Services;
using TaskTracker.Domain.Entities;
using TaskTracker.Domain.Exceptions;

namespace TaskTracker.Application.Services;

public sealed class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<TaskResponseDto> CreateAsync(int userId, CreateTaskRequestDto request, CancellationToken cancellationToken = default)
    {
        var task = new TaskItem
        {
            UserId = userId,
            ClientName = request.ClientName.Trim(),
            ProjectName = request.ProjectName.Trim(),
            Title = request.Title.Trim(),
            Eta = request.Eta,
            TaskDate = request.TaskDate,
            AssignedTo = request.AssignedTo.Trim(),
            AssignedBy = request.AssignedBy.Trim(),
            SupportType = request.SupportType.Trim(),
            PriorityType = request.PriorityType.Trim(),
            DescriptionField = request.DescriptionField?.Trim() ?? string.Empty
        };

        task.TaskId = await _taskRepository.AddAsync(task, cancellationToken);
        return MapToDto(task);
    }

    public async Task UpdateAsync(int userId, int taskId, UpdateTaskRequestDto request, CancellationToken cancellationToken = default)
    {
        var task = new TaskItem
        {
            TaskId = taskId,
            UserId = userId,
            ClientName = request.ClientName.Trim(),
            ProjectName = request.ProjectName.Trim(),
            Title = request.Title.Trim(),
            Eta = request.Eta,
            TaskDate = request.TaskDate,
            AssignedTo = request.AssignedTo.Trim(),
            AssignedBy = request.AssignedBy.Trim(),
            SupportType = request.SupportType.Trim(),
            PriorityType = request.PriorityType.Trim(),
            DescriptionField = request.DescriptionField?.Trim() ?? string.Empty
        };

        bool updated = await _taskRepository.UpdateAsync(task, cancellationToken);
        if (!updated)
        {
            throw new NotFoundException($"Task {taskId} was not found.");
        }
    }

    public async Task DeleteAsync(int userId, int taskId, CancellationToken cancellationToken = default)
    {
        bool deleted = await _taskRepository.DeleteAsync(taskId, userId, cancellationToken);
        if (!deleted)
        {
            throw new NotFoundException($"Task {taskId} was not found.");
        }
    }

    public async Task<IReadOnlyList<TaskResponseDto>> GetByDateAsync(int userId, DateOnly date, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TaskItem> tasks = await _taskRepository.GetByDateAsync(date, userId, cancellationToken);
        return tasks.Select(MapToDto).ToList();
    }

    public async Task<TaskResponseDto> GetByIdAsync(int userId, int taskId, CancellationToken cancellationToken = default)
    {
        TaskItem? task = await _taskRepository.GetByIdAsync(taskId, userId, cancellationToken);
        if (task is null)
        {
            throw new NotFoundException($"Task {taskId} was not found.");
        }

        return MapToDto(task);
    }

    public Task<int> GetCountAsync(int userId, CancellationToken cancellationToken = default)
    {
        return _taskRepository.CountByUserAsync(userId, cancellationToken);
    }

    private static TaskResponseDto MapToDto(TaskItem task) => new(
        task.TaskId,
        task.UserId,
        task.ClientName,
        task.ProjectName,
        task.Title,
        task.Eta,
        task.TaskDate,
        task.AssignedTo,
        task.AssignedBy,
        task.SupportType,
        task.PriorityType,
        task.DescriptionField);
}
