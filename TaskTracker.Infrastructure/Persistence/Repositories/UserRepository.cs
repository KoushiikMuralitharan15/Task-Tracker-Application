using System.Data;
using Microsoft.Data.SqlClient;
using TaskTracker.Application.Interfaces.Persistence;
using TaskTracker.Domain.Entities;
using TaskTracker.Domain.Exceptions;

namespace TaskTracker.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public UserRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<Guid> AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using SqlCommand command = SqlConnectionFactory.CreateStoredProcedure(connection, "sp_add_user");

        command.Parameters.Add("@userName", SqlDbType.NVarChar, 100).Value = user.Email;
        command.Parameters.Add("@password", SqlDbType.NVarChar, 255).Value = user.PasswordHash;

        try
        {
            object? result = await command.ExecuteScalarAsync(cancellationToken);
            if (result is Guid userId)
            {
                return userId;
            }

            throw new DataException(
            "The stored procedure did not return a valid UserId.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627 or 50001)
        {
            throw new ConflictException($"A user with this email '{user.Email}' already exists.");
        }
    }

    public async Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using SqlCommand command = SqlConnectionFactory.CreateStoredProcedure(connection, "sp_get_logged_user");

        command.Parameters.Add("@userName", SqlDbType.NVarChar, 100).Value = userName;
        command.Parameters.Add("@password", SqlDbType.NVarChar, 255).Value = DBNull.Value;

        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new User
        {
            UserId = reader.GetGuid(reader.GetOrdinal("UserId")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            PasswordHash = reader.GetString(reader.GetOrdinal("passcode"))
        };
    }
}
