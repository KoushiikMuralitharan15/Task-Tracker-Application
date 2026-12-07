using System.Data;
using Microsoft.Data.SqlClient;
using TaskTracker.Application.Interfaces.Persistence;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Persistence.Repositories;

public sealed class ActivityRepository : IActivityRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ActivityRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<int> AddAsync(int userId, ActivityItem activity, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using SqlCommand command = SqlConnectionFactory.CreateStoredProcedure(connection, "sp_add_activities");

        command.Parameters.Add("@taskId", SqlDbType.Int).Value = activity.TaskId;
        command.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
        command.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = activity.Title;
        command.Parameters.Add("@DescriptionField", SqlDbType.NVarChar, -1).Value = activity.DescriptionField;
        command.Parameters.Add("@ActivityHours", SqlDbType.Decimal).Value = activity.ActivityHours;

        object? result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(int userId, ActivityItem activity, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using SqlCommand command = SqlConnectionFactory.CreateStoredProcedure(connection, "sp_edit_activity");

        command.Parameters.Add("@activityId", SqlDbType.Int).Value = activity.ActivityId;
        command.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
        command.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = activity.Title;
        command.Parameters.Add("@DescriptionField", SqlDbType.NVarChar, -1).Value = activity.DescriptionField;
        command.Parameters.Add("@ActivityHours", SqlDbType.Decimal).Value = activity.ActivityHours;

        int rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int activityId, int userId, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using SqlCommand command = SqlConnectionFactory.CreateStoredProcedure(connection, "sp_delete_activity");

        command.Parameters.Add("@activityId", SqlDbType.Int).Value = activityId;
        command.Parameters.Add("@userId", SqlDbType.Int).Value = userId;

        int rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    public async Task<IReadOnlyList<ActivityItem>> GetByTaskIdAsync(int taskId, int userId, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using SqlCommand command = SqlConnectionFactory.CreateStoredProcedure(connection, "sp_get_activity_by_task");

        command.Parameters.Add("@taskId", SqlDbType.Int).Value = taskId;
        command.Parameters.Add("@userId", SqlDbType.Int).Value = userId;

        return await ReadActivityListAsync(command, cancellationToken);
    }

    public async Task<IReadOnlyList<ActivityItem>> GetAllByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using SqlCommand command = SqlConnectionFactory.CreateStoredProcedure(connection, "sp_get_activities_by_user");

        command.Parameters.Add("@userId", SqlDbType.Int).Value = userId;

        return await ReadActivityListAsync(command, cancellationToken);
    }

    public async Task<ActivityItem?> GetByIdAsync(int activityId, int userId, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using SqlCommand command = SqlConnectionFactory.CreateStoredProcedure(connection, "sp_to_get_single_activity");

        command.Parameters.Add("@activityId", SqlDbType.Int).Value = activityId;
        command.Parameters.Add("@userId", SqlDbType.Int).Value = userId;

        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? MapActivity(reader) : null;
    }

    public async Task<(int ActivityCount, decimal TotalHours)> GetSummaryByUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using SqlCommand command = SqlConnectionFactory.CreateStoredProcedure(connection, "get_activities_by_usrId");

        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        int count = 0;
        decimal totalHours = 0m;

        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            count = reader.GetInt32(0);
        }

        if (await reader.NextResultAsync(cancellationToken) && await reader.ReadAsync(cancellationToken))
        {
            totalHours = reader.IsDBNull(0) ? 0m : reader.GetDecimal(0);
        }

        return (count, totalHours);
    }

    private static async Task<IReadOnlyList<ActivityItem>> ReadActivityListAsync(SqlCommand command, CancellationToken cancellationToken)
    {
        var activities = new List<ActivityItem>();
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            activities.Add(MapActivity(reader));
        }

        return activities;
    }

    private static ActivityItem MapActivity(SqlDataReader reader) => new()
    {
        TaskId = Convert.ToInt32(reader["TaskId"]),
        ActivityId = Convert.ToInt32(reader["ActivityId"]),
        Title = reader["Title"].ToString() ?? string.Empty,
        DescriptionField = reader["DescriptionField"].ToString() ?? string.Empty,
        ActivityHours = Convert.ToDecimal(reader["ActivityHours"])
    };
}
