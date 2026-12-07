using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SqlTasks.WpfClient;

public class ApiException : Exception
{
    public ApiException(string message) : base(message)
    {
    }
}

public class ApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _http;
    private string? _token;

    public ApiClient(string baseUrl)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(baseUrl, UriKind.Absolute)
        };
    }

    public async Task<LoginResponse> LoginAsync(string username, string password)
    {
        var response = await SendAsync<LoginResponse>(
            HttpMethod.Post,
            "api/auth/login",
            new { username, password },
            authorized: false);

        _token = response.Token;
        return response;
    }

    public async Task LogoutAsync()
    {
        try
        {
            await SendAsync<MessageResponse>(HttpMethod.Post, "api/auth/logout", new { }, authorized: true);
        }
        catch (Exception)
        {
        }
        finally
        {
            _token = null;
        }
    }

    public Task<List<TopicDto>> GetTopicsAsync() =>
        SendAsync<List<TopicDto>>(HttpMethod.Get, "api/topics", null, authorized: true);

    public Task<List<TaskDto>> GetTasksAsync() =>
        SendAsync<List<TaskDto>>(HttpMethod.Get, "api/tasks", null, authorized: true);

    public Task<TaskDto> CreateTaskAsync(string title, int topicId) =>
        SendAsync<TaskDto>(HttpMethod.Post, "api/tasks", new { title, topicId }, authorized: true);

    public async Task UpdateTaskAsync(int id, string title, int topicId, bool isDone)
    {
        await SendAsync<MessageResponse>(
            HttpMethod.Put,
            "api/tasks/" + id,
            new { title, topicId, isDone },
            authorized: true);
    }

    public async Task DeleteTaskAsync(int id)
    {
        await SendAsync<MessageResponse>(HttpMethod.Delete, "api/tasks/" + id, null, authorized: true);
    }

    private async Task<T> SendAsync<T>(HttpMethod method, string path, object? body, bool authorized)
    {
        using var request = new HttpRequestMessage(method, path);

        if (body is not null)
        {
            var json = JsonSerializer.Serialize(body);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        if (authorized)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
        }

        using var response = await SendRequestAsync(request);
        var text = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new ApiException(ReadError(text) ?? $"Ошибка запроса: {(int)response.StatusCode}.");
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            return default!;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(text, JsonOptions)
                   ?? throw new ApiException("Сервер вернул пустой ответ.");
        }
        catch (JsonException)
        {
            throw new ApiException("Сервер вернул некорректный ответ.");
        }
    }

    private async Task<HttpResponseMessage> SendRequestAsync(HttpRequestMessage request)
    {
        try
        {
            return await _http.SendAsync(request);
        }
        catch (HttpRequestException)
        {
            throw new ApiException("Не удалось подключиться к серверу. Проверьте, запущен ли SqlTasks.WebServer.");
        }
        catch (TaskCanceledException)
        {
            throw new ApiException("Сервер не ответил вовремя.");
        }
    }

    private static string? ReadError(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(text);
            if (document.RootElement.TryGetProperty("error", out var error))
            {
                return error.GetString();
            }
        }
        catch (JsonException)
        {
        }

        return null;
    }
}
