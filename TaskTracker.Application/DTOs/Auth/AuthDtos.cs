using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.Auth;

public sealed record RegisterRequestDto(
    [Required, MinLength(3), MaxLength(100)] string Email,
    [Required, MinLength(6), MaxLength(100)] string Password);

public sealed record LoginRequestDto(
    [Required] string Email,
    [Required] string Password);

public sealed record UserDto(int UserId, string Email);

public sealed record AuthResponseDto(
    Guid UserId,
    string Email,
    string Token,
    DateTime ExpiresAtUtc);
