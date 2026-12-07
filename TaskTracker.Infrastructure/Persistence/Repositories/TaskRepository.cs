using System.Data;
using Microsoft.Data.SqlClient;
using TaskTracker.Application.Interfaces.Persistence;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Persistence.Repositories;

public sealed class TaskRepository : ITaskRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public TaskRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<int> AddAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using SqlCommand command = SqlConnectionFactory.CreateStoredProcedure(connection, "sp_add_tasks");

        command.Parameters.Add("@fUserId", SqlDbType.Int).Value = task.UserId;
        AddTaskBodyParameters(command, task);

        object? result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using SqlCommand command = SqlConnectionFactory.CreateStoredProcedure(connection, "sp_edit_task");

        command.Parameters.Add("@taskID", SqlDbType.Int).Value = task.TaskId;
        command.Parameters.Add("@fUserId", SqlDbType.Int).Value = task.UserId;
        AddTaskBodyParameters(command, task);

        int rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int taskId, int userId, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using SqlCommand command = SqlConnectionFactory.CreateStoredProcedure(connection, "sp_delete_task");

        command.Parameters.Add("@taskID", SqlDbType.Int).Value = taskId;
        command.Parameters.Add("@fUserId", SqlDbType.Int).Value = userId;

        int rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    public async Task<IReadOnlyList<TaskItem>> GetByDateAsync(DateOnly date, int userId, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using SqlCommand command = SqlConnectionFactory.CreateStoredProcedure(connection, "sp_get_task_by_date");

        command.Parameters.Add("@TaskDate", SqlDbType.Date).Value = date.ToDateTime(TimeOnly.MinValue);
        command.Parameters.Add("@userId", SqlDbType.Int).Value = userId;

        var tasks = new List<TaskItem>();
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            tasks.Add(MapTask(reader));
        }

        return tasks;
    }

    public async Task<TaskItem?> GetByIdAsync(int taskId, int userId, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using SqlCommand command = SqlConnectionFactory.CreateStoredProcedure(connection, "sp_get_task_by_taskId");

        command.Parameters.Add("@taskId", SqlDbType.Int).Value = taskId;
        command.Parameters.Add("@userId", SqlDbType.Int).Value = userId;

        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? MapTask(reader) : null;
    }

    public async Task<int> CountByUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        await using SqlCommand command = SqlConnectionFactory.CreateStoredProcedure(connection, "sp_get_total_tasks");

        command.Parameters.Add("@userId", SqlDbType.Int).Value = userId;

        object? result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result);
    }

    private static void AddTaskBodyParameters(SqlCommand command, TaskItem task)
    {
        command.Parameters.Add("@clientName", SqlDbType.NVarChar, 150).Value = task.ClientName;
        command.Parameters.Add("@projectName", SqlDbType.NVarChar, 150).Value = task.ProjectName;
        command.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = task.Title;
        command.Parameters.Add("@ETa", SqlDbType.Decimal).Value = task.Eta;
        command.Parameters.Add("@taskDate", SqlDbType.Date).Value = task.TaskDate.ToDateTime(TimeOnly.MinValue);
        command.Parameters.Add("@assignedTo", SqlDbType.NVarChar, 150).Value = task.AssignedTo;
        command.Parameters.Add("@assignedBy", SqlDbType.NVarChar, 150).Value = task.AssignedBy;
        command.Parameters.Add("@supportType", SqlDbType.NVarChar, 100).Value = task.SupportType;
        command.Parameters.Add("@priorityType", SqlDbType.NVarChar, 50).Value = task.PriorityType;
        command.Parameters.Add("@descriptionField", SqlDbType.NVarChar, -1).Value = task.DescriptionField;
    }

    private static TaskItem MapTask(SqlDataReader reader)
    {
        object rawDate = reader["TaskDate"];
        DateOnly parsedDate = rawDate is DateTime dt
            ? DateOnly.FromDateTime(dt)
            : DateOnly.Parse(rawDate.ToString()!);

        return new TaskItem
        {
            UserId = Convert.ToInt32(reader["FUserId"]),
            TaskId = Convert.ToInt32(reader["TaskID"]),
            ClientName = reader["ClientName"].ToString() ?? string.Empty,
            ProjectName = reader["ProjectName"].ToString() ?? string.Empty,
            Title = reader["title"].ToString() ?? string.Empty,
            Eta = reader.GetDecimal(reader.GetOrdinal("ETA")),
            TaskDate = parsedDate,
            AssignedTo = reader["AssignedTo"].ToString() ?? string.Empty,
            AssignedBy = reader["AssignedBy"].ToString() ?? string.Empty,
            SupportType = reader["SupportType"].ToString() ?? string.Empty,
            PriorityType = reader["PriorityType"].ToString() ?? string.Empty,
            DescriptionField = reader["DescriptionField"].ToString() ?? string.Empty
        };
    }
}
