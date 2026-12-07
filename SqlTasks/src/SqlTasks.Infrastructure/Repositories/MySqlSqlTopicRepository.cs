using MySqlConnector;
using SqlTasks.Domain.Entities;
using SqlTasks.Infrastructure.Data;
using SqlTasks.Domain.Repositories;

namespace SqlTasks.Infrastructure.Repositories;

public class MySqlSqlTopicRepository : ISqlTopicRepository
{
    private readonly MySqlConnectionFactory _connectionFactory;

    public MySqlSqlTopicRepository(MySqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<SqlTopic>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT Id, Name, Description FROM SqlTopics ORDER BY Name;";

        await using var connection = _connectionFactory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var topics = new List<SqlTopic>();
        while (await reader.ReadAsync(cancellationToken))
        {
            topics.Add(Map(reader));
        }

        return topics;
    }

    public async Task<SqlTopic?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT Id, Name, Description FROM SqlTopics WHERE Id = @id LIMIT 1;";

        await using var connection = _connectionFactory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT COUNT(*) FROM SqlTopics;";

        await using var connection = _connectionFactory.Create();
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result);
    }

    private static SqlTopic Map(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1),
        Description = reader.GetString(2)
    };
}
