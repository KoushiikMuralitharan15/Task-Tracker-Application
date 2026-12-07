using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.Tasks;

public sealed record CreateTaskRequestDto(
    [Required, MaxLength(150)] string ClientName,
    [Required, MaxLength(150)] string ProjectName,
    [Required, MaxLength(200)] string Title,
    [Range(0, 10000)] decimal Eta,
    [Required] DateOnly TaskDate,
    [Required, MaxLength(150)] string AssignedTo,
    [Required, MaxLength(150)] string AssignedBy,
    [Required, MaxLength(100)] string SupportType,
    [Required, MaxLength(50)] string PriorityType,
    string? DescriptionField);

public sealed record UpdateTaskRequestDto(
    [Required, MaxLength(150)] string ClientName,
    [Required, MaxLength(150)] string ProjectName,
    [Required, MaxLength(200)] string Title,
    [Range(0, 10000)] decimal Eta,
    [Required] DateOnly TaskDate,
    [Required, MaxLength(150)] string AssignedTo,
    [Required, MaxLength(150)] string AssignedBy,
    [Required, MaxLength(100)] string SupportType,
    [Required, MaxLength(50)] string PriorityType,
    string? DescriptionField);

public sealed record TaskResponseDto(
    int TaskId,
    int UserId,
    string ClientName,
    string ProjectName,
    string Title,
    decimal Eta,
    DateOnly TaskDate,
    string AssignedTo,
    string AssignedBy,
    string SupportType,
    string PriorityType,
    string DescriptionField);
