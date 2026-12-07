using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.DTOs.Tasks;
using TaskTracker.Application.Interfaces.Services;
using TaskTrackerApplication.Extensions;

namespace TaskTrackerApplication.Controllers;

[Authorize]
[ApiController]
[Route("api/tasks")]
public sealed class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TaskResponseDto>> Create([FromBody] CreateTaskRequestDto request, CancellationToken cancellationToken)
    {
        TaskResponseDto created = await _taskService.CreateAsync(User.GetUserId(), request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { taskId = created.TaskId }, created);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TaskResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TaskResponseDto>>> GetByDate([FromQuery] DateOnly? date, CancellationToken cancellationToken)
    {
        DateOnly targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        IReadOnlyList<TaskResponseDto> tasks = await _taskService.GetByDateAsync(User.GetUserId(), targetDate, cancellationToken);
        return Ok(tasks);
    }

    [HttpGet("{taskId:int}")]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponseDto>> GetById(int taskId, CancellationToken cancellationToken)
    {
        TaskResponseDto task = await _taskService.GetByIdAsync(User.GetUserId(), taskId, cancellationToken);
        return Ok(task);
    }

    [HttpPut("{taskId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int taskId, [FromBody] UpdateTaskRequestDto request, CancellationToken cancellationToken)
    {
        await _taskService.UpdateAsync(User.GetUserId(), taskId, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{taskId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int taskId, CancellationToken cancellationToken)
    {
        await _taskService.DeleteAsync(User.GetUserId(), taskId, cancellationToken);
        return NoContent();
    }

    [HttpGet("count")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCount(CancellationToken cancellationToken)
    {
        int count = await _taskService.GetCountAsync(User.GetUserId(), cancellationToken);
        return Ok(new { totalTasks = count });
    }
}
