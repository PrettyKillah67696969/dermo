using System.IO;
using System.Text.Json;

namespace SqlTasks.WpfClient;

public static class AppConfig
{
    public static string ApiBaseUrl { get; } = Load();

    private static string Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path))
        {
            return "http://localhost:5000/";
        }

        try
        {
            var json = File.ReadAllText(path);
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.TryGetProperty("Api", out var api) &&
                api.TryGetProperty("BaseUrl", out var baseUrl))
            {
                var value = baseUrl.GetString();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }
        }
        catch (JsonException)
        {
        }

        return "http://localhost:5000/";
    }
}
