using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.DTOs.Activities;
using TaskTracker.Application.Interfaces.Services;
using TaskTrackerApplication.Extensions;

namespace TaskTrackerApplication.Controllers;

[Authorize]
[ApiController]
[Route("api/activities")]
public sealed class ActivitiesController : ControllerBase
{
    private readonly IActivityService _activityService;

    public ActivitiesController(IActivityService activityService)
    {
        _activityService = activityService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ActivityResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ActivityResponseDto>> Create([FromBody] CreateActivityRequestDto request, CancellationToken cancellationToken)
    {
        ActivityResponseDto created = await _activityService.CreateAsync(User.GetUserId(), request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { activityId = created.ActivityId }, created);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ActivityResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ActivityResponseDto>>> GetAll(CancellationToken cancellationToken)
    {
        IReadOnlyList<ActivityResponseDto> activities = await _activityService.GetAllByUserAsync(User.GetUserId(), cancellationToken);
        return Ok(activities);
    }

    [HttpGet("by-task/{taskId:int}")]
    [ProducesResponseType(typeof(IReadOnlyList<ActivityResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ActivityResponseDto>>> GetByTask(int taskId, CancellationToken cancellationToken)
    {
        IReadOnlyList<ActivityResponseDto> activities = await _activityService.GetByTaskIdAsync(User.GetUserId(), taskId, cancellationToken);
        return Ok(activities);
    }

    [HttpGet("{activityId:int}")]
    [ProducesResponseType(typeof(ActivityResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ActivityResponseDto>> GetById(int activityId, CancellationToken cancellationToken)
    {
        ActivityResponseDto activity = await _activityService.GetByIdAsync(User.GetUserId(), activityId, cancellationToken);
        return Ok(activity);
    }

    [HttpPut("{activityId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int activityId, [FromBody] UpdateActivityRequestDto request, CancellationToken cancellationToken)
    {
        await _activityService.UpdateAsync(User.GetUserId(), activityId, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{activityId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int activityId, CancellationToken cancellationToken)
    {
        await _activityService.DeleteAsync(User.GetUserId(), activityId, cancellationToken);
        return NoContent();
    }

    [HttpGet("summary")]
    [ProducesResponseType(typeof(ActivitySummaryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ActivitySummaryDto>> GetSummary(CancellationToken cancellationToken)
    {
        ActivitySummaryDto summary = await _activityService.GetSummaryAsync(User.GetUserId(), cancellationToken);
        return Ok(summary);
    }
}
