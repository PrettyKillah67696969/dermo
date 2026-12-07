using MySqlConnector;
using SqlTasks.Application.Abstractions;
using SqlTasks.Domain.Entities;

namespace SqlTasks.Infrastructure.Data;

public class DatabaseInitializer
{
    private static readonly (string Name, string Description)[] DefaultTopics =
    {
        ("SELECT", "Выборка данных: WHERE, ORDER BY, LIMIT"),
        ("JOIN", "Соединение таблиц: INNER, LEFT, RIGHT"),
        ("GROUP BY", "Группировка и агрегатные функции COUNT, SUM, AVG"),
        ("INSERT", "Добавление строк в таблицу"),
        ("UPDATE", "Изменение существующих строк"),
        ("DELETE", "Удаление строк и условие WHERE"),
        ("CREATE TABLE", "Создание таблиц, типы данных, ограничения"),
        ("ALTER TABLE", "Изменение структуры таблицы")
    };

    private readonly string _connectionString;
    private readonly IPasswordHasher _passwordHasher;

    public DatabaseInitializer(string connectionString, IPasswordHasher passwordHasher)
    {
        _connectionString = connectionString;
        _passwordHasher = passwordHasher;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var builder = new MySqlConnectionStringBuilder(_connectionString);
        var databaseName = builder.Database;
        if (string.IsNullOrWhiteSpace(databaseName))
        {
            throw new InvalidOperationException("В строке подключения не указана база данных.");
        }

        var safeDatabaseName = databaseName.Replace("`", "``");
        builder.Database = string.Empty;

        await using (var connection = new MySqlConnection(builder.ConnectionString))
        {
            await connection.OpenAsync(cancellationToken);
            await using var command = new MySqlCommand(
                $"CREATE DATABASE IF NOT EXISTS `{safeDatabaseName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;",
                connection);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        await using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync(cancellationToken);
            await CreateTablesAsync(connection, cancellationToken);
            await SeedTopicsAsync(connection, cancellationToken);
            var userId = await SeedAdminAsync(connection, cancellationToken);
            await SeedTasksAsync(connection, userId, cancellationToken);
        }
    }

    private static async Task CreateTablesAsync(MySqlConnection connection, CancellationToken cancellationToken)
    {
        var statements = new[]
        {
            """
            CREATE TABLE IF NOT EXISTS Users (
                id INT NOT NULL AUTO_INCREMENT,
                Username VARCHAR(45) NOT NULL,
                Password VARCHAR(255) NOT NULL,
                CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (id),
                UNIQUE KEY ux_users_username (Username)
            ) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;
            """,
            """
            CREATE TABLE IF NOT EXISTS SqlTopics (
                Id INT NOT NULL AUTO_INCREMENT,
                Name VARCHAR(45) NOT NULL,
                Description VARCHAR(255) NOT NULL,
                PRIMARY KEY (Id),
                UNIQUE KEY ux_topics_name (Name)
            ) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;
            """,
            """
            CREATE TABLE IF NOT EXISTS Tasks (
                id INT NOT NULL AUTO_INCREMENT,
                Users_id INT NOT NULL,
                SqlTopics_id INT NOT NULL,
                Title VARCHAR(45) NOT NULL,
                IsDone TINYINT(1) NOT NULL DEFAULT 0,
                CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (id),
                KEY ix_tasks_user (Users_id),
                KEY ix_tasks_topic (SqlTopics_id),
                CONSTRAINT fk_tasks_user FOREIGN KEY (Users_id) REFERENCES Users (id) ON DELETE CASCADE,
                CONSTRAINT fk_tasks_topic FOREIGN KEY (SqlTopics_id) REFERENCES SqlTopics (Id)
            ) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;
            """
        };

        foreach (var sql in statements)
        {
            await using var command = new MySqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task SeedTopicsAsync(MySqlConnection connection, CancellationToken cancellationToken)
    {
        await using (var countCommand = new MySqlCommand("SELECT COUNT(*) FROM SqlTopics;", connection))
        {
            var count = Convert.ToInt32(await countCommand.ExecuteScalarAsync(cancellationToken));
            if (count > 0)
            {
                return;
            }
        }

        foreach (var topic in DefaultTopics)
        {
            await using var command = new MySqlCommand(
                "INSERT INTO SqlTopics (Name, Description) VALUES (@name, @description);",
                connection);
            command.Parameters.AddWithValue("@name", topic.Name);
            command.Parameters.AddWithValue("@description", topic.Description);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task<int> SeedAdminAsync(MySqlConnection connection, CancellationToken cancellationToken)
    {
        await using (var findCommand = new MySqlCommand(
            "SELECT id FROM Users WHERE Username = @username LIMIT 1;",
            connection))
        {
            findCommand.Parameters.AddWithValue("@username", "admin");
            var existing = await findCommand.ExecuteScalarAsync(cancellationToken);
            if (existing is not null)
            {
                return Convert.ToInt32(existing);
            }
        }

        var admin = new User
        {
            Username = "admin",
            PasswordHash = _passwordHasher.Hash("admin123"),
            CreatedAt = DateTime.Now
        };

        await using var insertCommand = new MySqlCommand(
            """
            INSERT INTO Users (Username, Password, CreatedAt)
            VALUES (@username, @password, @createdAt);
            SELECT LAST_INSERT_ID();
            """,
            connection);
        insertCommand.Parameters.AddWithValue("@username", admin.Username);
        insertCommand.Parameters.AddWithValue("@password", admin.PasswordHash);
        insertCommand.Parameters.AddWithValue("@createdAt", admin.CreatedAt);

        return Convert.ToInt32(await insertCommand.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task SeedTasksAsync(MySqlConnection connection, int userId, CancellationToken cancellationToken)
    {
        await using (var countCommand = new MySqlCommand("SELECT COUNT(*) FROM Tasks WHERE Users_id = @userId;", connection))
        {
            countCommand.Parameters.AddWithValue("@userId", userId);
            var count = Convert.ToInt32(await countCommand.ExecuteScalarAsync(cancellationToken));
            if (count > 0)
            {
                return;
            }
        }

        var demo = new[]
        {
            ("Разобраться с INNER JOIN", "JOIN", true),
            ("Написать запрос с GROUP BY", "GROUP BY", false),
            ("Повторить UPDATE с WHERE", "UPDATE", false)
        };

        foreach (var (title, topicName, isDone) in demo)
        {
            await using var command = new MySqlCommand(
                """
                INSERT INTO Tasks (Users_id, SqlTopics_id, Title, IsDone, CreatedAt)
                SELECT @userId, Id, @title, @isDone, NOW()
                FROM SqlTopics
                WHERE Name = @topicName;
                """,
                connection);
            command.Parameters.AddWithValue("@userId", userId);
            command.Parameters.AddWithValue("@title", title);
            command.Parameters.AddWithValue("@isDone", isDone);
            command.Parameters.AddWithValue("@topicName", topicName);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
