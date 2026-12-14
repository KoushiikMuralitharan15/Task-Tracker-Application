using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces.Persistence;

public interface IUserRepository
{
    Task<Guid> AddAsync(User user, CancellationToken cancellationToken = default);
    Task<User?> GetByUserNameAsync(string email, CancellationToken cancellationToken = default);
}
