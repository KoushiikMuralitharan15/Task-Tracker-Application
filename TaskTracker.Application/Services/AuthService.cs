using TaskTracker.Application.DTOs.Auth;
using TaskTracker.Application.Interfaces.Persistence;
using TaskTracker.Application.Interfaces.Security;
using TaskTracker.Application.Interfaces.Services;
using TaskTracker.Domain.Entities;
using TaskTracker.Domain.Exceptions;

namespace TaskTracker.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
    {
        string userEmail = request.Email.Trim();
        if (string.IsNullOrWhiteSpace(userEmail))
        {
            throw new ValidationException("Username cannot be empty.");
        }

        User? existing = await _userRepository.GetByUserNameAsync(userEmail, cancellationToken);
        if (existing is not null)
        {
            throw new ConflictException($"The email '{userEmail}' is already used.");
        }

        var user = new User
        {
            Email = userEmail,
            PasswordHash = _passwordHasher.Hash(request.Password)
        };

        user.UserId = await _userRepository.AddAsync(user, cancellationToken);
        var (token, expiresAtUtc) = _jwtTokenGenerator.GenerateToken(user);

        return new AuthResponseDto(user.UserId, user.Email, token, expiresAtUtc);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        string userEmail = request.Email.Trim();
        User? user = await _userRepository.GetByUserNameAsync(userEmail, cancellationToken);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid username or password.");
        }

        var (token, expiresAtUtc) = _jwtTokenGenerator.GenerateToken(user);
        return new AuthResponseDto(user.UserId, user.Email, token, expiresAtUtc);
    }
}
