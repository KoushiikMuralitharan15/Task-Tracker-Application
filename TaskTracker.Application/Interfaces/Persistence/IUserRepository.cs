using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces.Persistence;

public interface IUserRepository
{
    Task<int> AddAsync(User user, CancellationToken cancellationToken = default);
    Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default);
}
