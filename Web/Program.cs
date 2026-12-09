using System.Net;
using System.Text;
using System.Text.Json;

namespace WebServer;

internal static class Program
{
    private static ITodoRepository _todos = null!;
    private static readonly TokenStore Tokens = new(TimeSpan.FromHours(8));

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static async Task Main(string[] args)
    {
        int port = args.Length > 0 && int.TryParse(args[0], out int parsed) ? parsed : 8080;

        _todos = TodoRepositoryFactory.Create(out string storage);

        using var listener = new HttpListener();

        if (!HttpListener.IsSupported)
        {
            Console.Error.WriteLine("HttpListener не поддерживается на этой ОС");
            return;
        }

        listener.Prefixes.Add("http://*:" + port + "/");

        try
        {
            listener.Start();
        }
        catch (HttpListenerException ex)
        {
            Console.Error.WriteLine("Не удалось занять порт " + port + ": " + ex.Message);
            Console.Error.WriteLine("Разреши адрес от имени администратора:");
            Console.Error.WriteLine("  netsh http add urlacl url=http://*:" + port + "/ user=Everyone");
            return;
        }

        Console.WriteLine("Хранилище задач: " + storage);
        Console.WriteLine("Сайт: http://localhost:" + port + "/");
        Console.WriteLine("API: /api/auth, /api/logout, /api/todos");
        Console.WriteLine("Ctrl+C — остановить");

        while (true)
        {
            HttpListenerContext context;
            try
            {
                context = await listener.GetContextAsync();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Ошибка приёма запроса: " + ex.Message);
                continue;
            }

            _ = Task.Run(() => HandleAsync(context));
        }
    }

    private static async Task HandleAsync(HttpListenerContext context)
    {
        var request = context.Request;
        var response = context.Response;

        try
        {
            string path = request.Url?.AbsolutePath ?? "/";
            string method = request.HttpMethod;

            if (method is "GET" or "POST" && path is "/" or "/index.html")
            {
                await ServeSiteAsync(response);
                return;
            }

            if (path.StartsWith("/api/", StringComparison.Ordinal))
            {
                await HandleApiAsync(context);
                return;
            }

            await WriteTextAsync(response, 404, "text/plain; charset=utf-8", "Не найдено");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Ошибка обработки: " + ex.Message);
            try
            {
                await WriteTextAsync(response, 500, "text/plain; charset=utf-8", "Ошибка сервера");
            }
            catch
            {
            }
        }
        finally
        {
            response.Close();
        }
    }

    private static async Task HandleApiAsync(HttpListenerContext context)
    {
        var request = context.Request;
        var response = context.Response;
        string path = request.Url?.AbsolutePath ?? "/";
        string method = request.HttpMethod;

        string bodyText;
        using (var reader = new StreamReader(request.InputStream, request.ContentEncoding ?? Encoding.UTF8))
        {
            bodyText = await reader.ReadToEndAsync();
        }

        if (path == "/api/auth" && method == "POST")
        {
            LoginDto? dto = SafeDeserialize<LoginDto>(bodyText);

            if (dto == null)
            {
                await WriteJsonAsync(response, 400, new { error = "Неверный формат JSON" });
                return;
            }

            if (dto.Login == "adm" && dto.Password == "321321mistral")
            {
                string token = Tokens.Issue(dto.Login!);
                await WriteJsonAsync(response, 200, new { token, login = dto.Login });
                return;
            }

            await WriteJsonAsync(response, 401, new { error = "Неверный логин или пароль" });
            return;
        }

        if (path == "/api/logout" && method == "POST")
        {
            string? token = ReadBearer(request);

            if (token != null && Tokens.IsValid(token))
            {
                Tokens.Revoke(token);
            }

            await WriteJsonAsync(response, 200, new { ok = true });
            return;
        }

        if (path == "/api/todos" && method == "GET")
        {
            if (!IsAuthorized(request))
            {
                await UnauthorizedAsync(response);
                return;
            }

            await WriteJsonAsync(response, 200, _todos.GetAll());
            return;
        }

        if (path == "/api/todos" && method == "POST")
        {
            if (!IsAuthorized(request))
            {
                await UnauthorizedAsync(response);
                return;
            }

            TodoDto? dto = SafeDeserialize<TodoDto>(bodyText);

            if (dto == null || string.IsNullOrWhiteSpace(dto.Name))
            {
                await WriteJsonAsync(response, 400, new { error = "Поле name обязательно" });
                return;
            }

            TodoItem item = _todos.Add(dto.Name.Trim(), (dto.Text ?? "").Trim());
            await WriteJsonAsync(response, 201, item);
            return;
        }

        if (path.StartsWith("/api/todos/", StringComparison.Ordinal) && int.TryParse(path.AsSpan("/api/todos/".Length), out int id))
        {
            if (!IsAuthorized(request))
            {
                await UnauthorizedAsync(response);
                return;
            }

            if (method == "PUT")
            {
                TodoDto? dto = SafeDeserialize<TodoDto>(bodyText);

                if (dto == null || string.IsNullOrWhiteSpace(dto.Name))
                {
                    await WriteJsonAsync(response, 400, new { error = "Поле name обязательно" });
                    return;
                }

                TodoItem? updated = _todos.Update(id, dto.Name.Trim(), (dto.Text ?? "").Trim());

                if (updated == null)
                {
                    await WriteJsonAsync(response, 404, new { error = "Задача не найдена" });
                    return;
                }

                await WriteJsonAsync(response, 200, updated);
                return;
            }

            if (method == "DELETE")
            {
                bool deleted = _todos.Delete(id);

                if (!deleted)
                {
                    await WriteJsonAsync(response, 404, new { error = "Задача не найдена" });
                    return;
                }

                await WriteJsonAsync(response, 200, new { ok = true });
                return;
            }
        }

        await WriteJsonAsync(response, 404, new { error = "API не найдено" });
    }

    private static bool IsAuthorized(HttpListenerRequest request)
    {
        string? token = ReadBearer(request);
        return token != null && Tokens.IsValid(token);
    }

    private static string? ReadBearer(HttpListenerRequest request)
    {
        string header = request.Headers["Authorization"] ?? "";
        const string prefix = "Bearer ";

        if (!header.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        string token = header[prefix.Length..].Trim();
        return token.Length == 0 ? null : token;
    }

    private static Task UnauthorizedAsync(HttpListenerResponse response)
    {
        return WriteJsonAsync(response, 401, new { error = "Нужен токен. Заголовок Authorization: Bearer <token>" });
    }

    private static async Task ServeSiteAsync(HttpListenerResponse response)
    {
        string html = await EmbeddedSite.GetHtmlAsync();
        byte[] body = Encoding.UTF8.GetBytes(html);
        response.ContentType = "text/html; charset=utf-8";
        response.ContentLength64 = body.Length;
        await response.OutputStream.WriteAsync(body);
    }

    private static T? SafeDeserialize<T>(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        catch (JsonException)
        {
            return default;
        }
    }

    private static async Task WriteJsonAsync(HttpListenerResponse response, int status, object payload)
    {
        string json = JsonSerializer.Serialize(payload, JsonOptions);
        await WriteTextAsync(response, status, "application/json; charset=utf-8", json);
    }

    private static async Task WriteTextAsync(HttpListenerResponse response, int status, string contentType, string text)
    {
        byte[] body = Encoding.UTF8.GetBytes(text);
        response.StatusCode = status;
        response.ContentType = contentType;
        response.ContentLength64 = body.Length;
        await response.OutputStream.WriteAsync(body);
    }

    private sealed class LoginDto
    {
        public string? Login { get; set; }
        public string? Password { get; set; }
    }

    private sealed class TodoDto
    {
        public string? Name { get; set; }
        public string? Text { get; set; }
    }
}
