using MySqlConnector;

namespace SqlTasks.Infrastructure.Data;

public class MySqlConnectionFactory
{
    public MySqlConnectionFactory(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Не задана строка подключения к MySQL.", nameof(connectionString));
        }

        ConnectionString = connectionString;
    }

    public string ConnectionString { get; }

    public MySqlConnection Create() => new(ConnectionString);
}
