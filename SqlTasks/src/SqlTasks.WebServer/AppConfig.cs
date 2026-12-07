using System.Text.Json;

namespace SqlTasks.WebServer;

public class AppConfig
{
    public DatabaseConfig Database { get; set; } = new();
    public ServerConfig Server { get; set; } = new();

    public static AppConfig Load(string? path = null)
    {
        path ??= Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path))
        {
            return new AppConfig();
        }

        var json = File.ReadAllText(path);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<AppConfig>(json, options) ?? new AppConfig();
    }

    public class DatabaseConfig
    {
        public string ConnectionString { get; set; } =
            "Server=localhost;Port=3306;User ID=root;Password=;Database=sqltasks;CharSet=utf8mb4;";

        public bool AutoInitialize { get; set; } = true;
    }

    public class ServerConfig
    {
        public string Prefix { get; set; } = "http://localhost:5000/";
    }
}
