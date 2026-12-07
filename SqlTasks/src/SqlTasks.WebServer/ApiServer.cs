using System.Net;
using System.Text;
using System.Text.Json;
using SqlTasks.Application.Common;
using SqlTasks.Application.Models;
using SqlTasks.Application.Services;

namespace SqlTasks.WebServer;

public class ApiServer
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpListener _listener = new();
    private readonly AuthService _authService;
    private readonly TaskService _taskService;
    private readonly byte[]? _indexHtml;

    public ApiServer(string prefix, AuthService authService, TaskService taskService, string staticRoot)
    {
        _authService = authService;
        _taskService = taskService;
        _listener.Prefixes.Add(prefix);

        var indexPath = Path.Combine(staticRoot, "index.html");
        if (File.Exists(indexPath))
        {
            _indexHtml = File.ReadAllBytes(indexPath);
        }
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        _listener.Start();
        Console.WriteLine($"Сервер запущен: {string.Join(", ", _listener.Prefixes)}");
        Console.WriteLine("Веб-клиент: " + string.Join(", ", _listener.Prefixes));
        Console.WriteLine("Остановка: Ctrl+C");

        using var registration = cancellationToken.Register(() =>
        {
            try
            {
                _listener.Stop();
            }
            catch (ObjectDisposedException)
            {
            }
        });

        while (!cancellationToken.IsCancellationRequested)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (HttpListenerException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }

            _ = Task.Run(() => HandleAsync(context), CancellationToken.None);
        }
    }

    private async Task HandleAsync(HttpListenerContext context)
    {
        try
        {
            await RouteAsync(context, CancellationToken.None);
        }
        catch (AppException exception)
        {
            await TryWriteJsonAsync(context.Response, exception.StatusCode, new { error = exception.Message });
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Ошибка обработки запроса: {exception}");
            await TryWriteJsonAsync(context.Response, 500, new { error = "Внутренняя ошибка сервера." });
        }
    }

    private async Task RouteAsync(HttpListenerContext context, CancellationToken cancellationToken)
    {
        var request = context.Request;
        var path = request.Url?.AbsolutePath ?? "/";
        var method = request.HttpMethod;

        if (path == "/" && method == "GET")
        {
            await WriteIndexAsync(context.Response);
            return;
        }

        if (path == "/favicon.ico")
        {
            context.Response.StatusCode = 204;
            context.Response.Close();
            return;
        }

        if (path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
        {
            await HandleApiAsync(context, path, method, cancellationToken);
            return;
        }

        await WriteJsonAsync(context.Response, 404, new { error = "Страница не найдена." }, cancellationToken);
    }

    private async Task HandleApiAsync(HttpListenerContext context, string path, string method, CancellationToken cancellationToken)
    {
        if (path == "/api/health" && method == "GET")
        {
            await WriteJsonAsync(context.Response, 200, new { status = "ok" }, cancellationToken);
            return;
        }

        if (path == "/api/auth/login" && method == "POST")
        {
            var request = await ReadJsonAsync<LoginRequest>(context.Request, cancellationToken);
            var result = await _authService.LoginAsync(request, cancellationToken);
            await WriteJsonAsync(context.Response, 200, result, cancellationToken);
            return;
        }

        if (path == "/api/auth/logout" && method == "POST")
        {
            var token = RequireToken(context.Request);
            _authService.Logout(token);
            await WriteJsonAsync(context.Response, 200, new { message = "Выход выполнен." }, cancellationToken);
            return;
        }

        if (path == "/api/topics" && method == "GET")
        {
            RequireSession(context.Request);
            var topics = await _taskService.GetTopicsAsync(cancellationToken);
            await WriteJsonAsync(context.Response, 200, topics, cancellationToken);
            return;
        }

        if (path == "/api/tasks" && method == "GET")
        {
            var session = RequireSession(context.Request);
            var tasks = await _taskService.GetTasksAsync(session.UserId, cancellationToken);
            await WriteJsonAsync(context.Response, 200, tasks, cancellationToken);
            return;
        }

        if (path == "/api/tasks" && method == "POST")
        {
            var session = RequireSession(context.Request);
            var request = await ReadJsonAsync<CreateTaskRequest>(context.Request, cancellationToken);
            var task = await _taskService.CreateAsync(session.UserId, request, cancellationToken);
            await WriteJsonAsync(context.Response, 201, task, cancellationToken);
            return;
        }

        if (path.StartsWith("/api/tasks/", StringComparison.OrdinalIgnoreCase))
        {
            var session = RequireSession(context.Request);
            var idText = path["/api/tasks/".Length..];
            if (!int.TryParse(idText, out var taskId) || taskId <= 0)
            {
                throw new AppException(400, "Некорректный идентификатор задачи.");
            }

            if (method == "PUT")
            {
                var request = await ReadJsonAsync<UpdateTaskRequest>(context.Request, cancellationToken);
                await _taskService.UpdateAsync(session.UserId, taskId, request, cancellationToken);
                await WriteJsonAsync(context.Response, 200, new { message = "Задача обновлена." }, cancellationToken);
                return;
            }

            if (method == "DELETE")
            {
                await _taskService.DeleteAsync(session.UserId, taskId, cancellationToken);
                await WriteJsonAsync(context.Response, 200, new { message = "Задача удалена." }, cancellationToken);
                return;
            }
        }

        await WriteJsonAsync(context.Response, 404, new { error = "Метод API не найден." }, cancellationToken);
    }

    private AuthSession RequireSession(HttpListenerRequest request)
    {
        var token = RequireToken(request);
        var session = _authService.GetSession(token);
        if (session is null)
        {
            throw new AppException(401, "Токен недействителен или истёк.");
        }

        return session;
    }

    private static string RequireToken(HttpListenerRequest request)
    {
        var header = request.Headers["Authorization"];
        if (string.IsNullOrWhiteSpace(header) ||
            !header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException(401, "Требуется авторизация.");
        }

        var token = header["Bearer ".Length..].Trim();
        if (token.Length == 0)
        {
            throw new AppException(401, "Требуется авторизация.");
        }

        return token;
    }

    private static async Task<T> ReadJsonAsync<T>(HttpListenerRequest request, CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(
            request.InputStream,
            request.ContentEncoding ?? Encoding.UTF8);

        var body = await reader.ReadToEndAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new AppException(400, "Пустое тело запроса.");
        }

        try
        {
            return JsonSerializer.Deserialize<T>(body, JsonOptions)
                ?? throw new AppException(400, "Некорректный JSON.");
        }
        catch (JsonException)
        {
            throw new AppException(400, "Некорректный JSON.");
        }
    }

    private async Task WriteIndexAsync(HttpListenerResponse response)
    {
        if (_indexHtml is null)
        {
            await WriteJsonAsync(response, 404, new { error = "Файл wwwroot/index.html не найден." }, CancellationToken.None);
            return;
        }

        response.StatusCode = 200;
        response.ContentType = "text/html; charset=utf-8";
        response.ContentLength64 = _indexHtml.Length;
        await response.OutputStream.WriteAsync(_indexHtml, CancellationToken.None);
        response.Close();
    }

    private static async Task WriteJsonAsync(
        HttpListenerResponse response,
        int statusCode,
        object payload,
        CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(payload, JsonOptions);
        var bytes = Encoding.UTF8.GetBytes(json);

        response.StatusCode = statusCode;
        response.ContentType = "application/json; charset=utf-8";
        response.ContentLength64 = bytes.Length;
        await response.OutputStream.WriteAsync(bytes, cancellationToken);
        response.Close();
    }

    private static async Task TryWriteJsonAsync(HttpListenerResponse response, int statusCode, object payload)
    {
        try
        {
            await WriteJsonAsync(response, statusCode, payload, CancellationToken.None);
        }
        catch (Exception)
        {
            try
            {
                response.Abort();
            }
            catch (Exception)
            {
            }
        }
    }
}
