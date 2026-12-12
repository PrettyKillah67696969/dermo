using MySql.Data.MySqlClient;

namespace WebServer;

internal sealed class TodoItem
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Text { get; init; } = "";
    public string CreatedAt { get; init; } = "";
}

internal interface ITodoRepository
{
    IReadOnlyList<TodoItem> GetAll();
    TodoItem Add(string name, string text);
    TodoItem? Update(int id, string name, string text);
    bool Delete(int id);
}

internal static class TodoRepositoryFactory
{
    private const string DefaultConnection = "server=localhost;user=root;password=root;database=dobrota;";

    public static ITodoRepository Create(out string description)
    {
        string connectionString = Environment.GetEnvironmentVariable("DERMO_DB") ?? DefaultConnection;
        MySqlTodoRepository? mysql = MySqlTodoRepository.TryCreate(connectionString, out string error);

        if (mysql != null)
        {
            description = "MySQL";
            return mysql;
        }

        description = "в памяти, MySQL недоступен: " + error;
        return new MemoryTodoRepository();
    }
}

internal sealed class MemoryTodoRepository : ITodoRepository
{
    private readonly object _gate = new();
    private readonly List<TodoItem> _items = new();
    private int _lastId;

    public IReadOnlyList<TodoItem> GetAll()
    {
        lock (_gate)
        {
            return _items.ToArray();
        }
    }

    public TodoItem Add(string name, string text)
    {
        lock (_gate)
        {
            var item = new TodoItem
            {
                Id = ++_lastId,
                Name = name,
                Text = text,
                CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            _items.Add(item);
            return item;
        }
    }

    public TodoItem? Update(int id, string name, string text)
    {
        lock (_gate)
        {
            int index = _items.FindIndex(t => t.Id == id);

            if (index < 0)
            {
                return null;
            }

            var item = new TodoItem
            {
                Id = id,
                Name = name,
                Text = text,
                CreatedAt = _items[index].CreatedAt
            };

            _items[index] = item;
            return item;
        }
    }

    public bool Delete(int id)
    {
        lock (_gate)
        {
            return _items.RemoveAll(t => t.Id == id) > 0;
        }
    }
}

internal sealed class MySqlTodoRepository : ITodoRepository
{
    private readonly string _connectionString;

    private MySqlTodoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public static MySqlTodoRepository? TryCreate(string connectionString, out string error)
    {
        try
        {
            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            using var command = new MySqlCommand("SELECT todo_id FROM to_do LIMIT 1", connection);
            command.ExecuteScalar();

            error = "";
            return new MySqlTodoRepository(connectionString);
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return null;
        }
    }

    public IReadOnlyList<TodoItem> GetAll()
    {
        var items = new List<TodoItem>();

        using var connection = Open();
        using var command = new MySqlCommand("SELECT todo_id, name, text, created_at FROM to_do ORDER BY todo_id", connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            items.Add(Map(reader));
        }

        return items;
    }

    public TodoItem Add(string name, string text)
    {
        using var connection = Open();

        using (var insert = new MySqlCommand("INSERT INTO to_do (name, text, created_at, User_idUser) VALUES (@name, @text, NOW(), 1)", connection))
        {
            insert.Parameters.AddWithValue("@name", name);
            insert.Parameters.AddWithValue("@text", text);
            insert.ExecuteNonQuery();
        }

        using var select = new MySqlCommand("SELECT todo_id, name, text, created_at FROM to_do WHERE todo_id = LAST_INSERT_ID()", connection);
        using var reader = select.ExecuteReader();
        reader.Read();
        return Map(reader);
    }

    public TodoItem? Update(int id, string name, string text)
    {
        using var connection = Open();

        using (var update = new MySqlCommand("UPDATE to_do SET name = @name, text = @text WHERE todo_id = @id", connection))
        {
            update.Parameters.AddWithValue("@name", name);
            update.Parameters.AddWithValue("@text", text);
            update.Parameters.AddWithValue("@id", id);

            if (update.ExecuteNonQuery() == 0)
            {
                return null;
            }
        }

        using var select = new MySqlCommand("SELECT todo_id, name, text, created_at FROM to_do WHERE todo_id = @id", connection);
        select.Parameters.AddWithValue("@id", id);
        using var reader = select.ExecuteReader();

        return reader.Read() ? Map(reader) : null;
    }

    public bool Delete(int id)
    {
        using var connection = Open();
        using var delete = new MySqlCommand("DELETE FROM to_do WHERE todo_id = @id", connection);
        delete.Parameters.AddWithValue("@id", id);
        return delete.ExecuteNonQuery() > 0;
    }

    private MySqlConnection Open()
    {
        var connection = new MySqlConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private static TodoItem Map(MySqlDataReader reader)
    {
        return new TodoItem
        {
            Id = Convert.ToInt32(reader["todo_id"]),
            Name = Convert.ToString(reader["name"]) ?? "",
            Text = Convert.ToString(reader["text"]) ?? "",
            CreatedAt = Convert.ToDateTime(reader["created_at"]).ToString("yyyy-MM-dd HH:mm:ss")
        };
    }
}
