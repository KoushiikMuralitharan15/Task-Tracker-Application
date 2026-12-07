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
        string userName = request.UserName.Trim();
        if (string.IsNullOrWhiteSpace(userName))
        {
            throw new ValidationException("Username cannot be empty.");
        }

        User? existing = await _userRepository.GetByUserNameAsync(userName, cancellationToken);
        if (existing is not null)
        {
            throw new ConflictException($"Username '{userName}' is already taken.");
        }

        var user = new User
        {
            UserName = userName,
            PasswordHash = _passwordHasher.Hash(request.Password)
        };

        user.UserId = await _userRepository.AddAsync(user, cancellationToken);
        var (token, expiresAtUtc) = _jwtTokenGenerator.GenerateToken(user);

        return new AuthResponseDto(user.UserId, user.UserName, token, expiresAtUtc);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        string userName = request.UserName.Trim();
        User? user = await _userRepository.GetByUserNameAsync(userName, cancellationToken);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid username or password.");
        }

        var (token, expiresAtUtc) = _jwtTokenGenerator.GenerateToken(user);
        return new AuthResponseDto(user.UserId, user.UserName, token, expiresAtUtc);
    }
}
