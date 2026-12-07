using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.Auth;

public sealed record RegisterRequestDto(
    [Required, MinLength(3), MaxLength(100)] string UserName,
    [Required, MinLength(6), MaxLength(100)] string Password);

public sealed record LoginRequestDto(
    [Required] string UserName,
    [Required] string Password);

public sealed record UserDto(int UserId, string UserName);

public sealed record AuthResponseDto(
    int UserId,
    string UserName,
    string Token,
    DateTime ExpiresAtUtc);
