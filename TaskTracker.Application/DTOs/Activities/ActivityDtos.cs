using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.Activities;

public sealed record CreateActivityRequestDto(
    [Range(1, int.MaxValue)] int TaskId,
    [Required, MaxLength(200)] string Title,
    string? DescriptionField,
    [Range(0.01, 24.0)] decimal ActivityHours);

public sealed record UpdateActivityRequestDto(
    [Required, MaxLength(200)] string Title,
    string? DescriptionField,
    [Range(0.01, 24.0)] decimal ActivityHours);

public sealed record ActivityResponseDto(
    int ActivityId,
    int TaskId,
    string Title,
    string DescriptionField,
    decimal ActivityHours);

public sealed record ActivitySummaryDto(
    int ActivityCount,
    decimal TotalActivityHours);
