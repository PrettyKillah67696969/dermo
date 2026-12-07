using MySqlConnector;
using SqlTasks.Domain.Entities;
using SqlTasks.Infrastructure.Data;
using SqlTasks.Domain.Repositories;

namespace SqlTasks.Infrastructure.Repositories;

public class MySqlTaskRepository : ITaskRepository
{
    private const string SelectColumns = "id, Users_id, SqlTopics_id, Title, IsDone, CreatedAt";

    private readonly MySqlConnectionFactory _connectionFactory;

    public MySqlTaskRepository(MySqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<TaskItem>> GetByUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        const string sql = $"""
            SELECT {SelectColumns}
            FROM Tasks
            WHERE Users_id = @userId
            ORDER BY id;
            """;

        await using var connection = _connectionFactory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@userId", userId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var tasks = new List<TaskItem>();
        while (await reader.ReadAsync(cancellationToken))
        {
            tasks.Add(Map(reader));
        }

        return tasks;
    }

    public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = $"SELECT {SelectColumns} FROM Tasks WHERE id = @id LIMIT 1;";

        await using var connection = _connectionFactory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    public async Task<int> CreateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO Tasks (Users_id, SqlTopics_id, Title, IsDone, CreatedAt)
            VALUES (@userId, @topicId, @title, @isDone, @createdAt);
            SELECT LAST_INSERT_ID();
            """;

        await using var connection = _connectionFactory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@userId", task.UserId);
        command.Parameters.AddWithValue("@topicId", task.SqlTopicId);
        command.Parameters.AddWithValue("@title", task.Title);
        command.Parameters.AddWithValue("@isDone", task.IsDone);
        command.Parameters.AddWithValue("@createdAt", task.CreatedAt == default ? DateTime.Now : task.CreatedAt);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE Tasks
            SET Title = @title, SqlTopics_id = @topicId, IsDone = @isDone
            WHERE id = @id AND Users_id = @userId;
            """;

        await using var connection = _connectionFactory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@title", task.Title);
        command.Parameters.AddWithValue("@topicId", task.SqlTopicId);
        command.Parameters.AddWithValue("@isDone", task.IsDone);
        command.Parameters.AddWithValue("@id", task.Id);
        command.Parameters.AddWithValue("@userId", task.UserId);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteAsync(int id, int userId, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM Tasks WHERE id = @id AND Users_id = @userId;";

        await using var connection = _connectionFactory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@userId", userId);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    private static TaskItem Map(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        UserId = reader.GetInt32(1),
        SqlTopicId = reader.GetInt32(2),
        Title = reader.GetString(3),
        IsDone = reader.GetBoolean(4),
        CreatedAt = reader.GetDateTime(5)
    };
}
