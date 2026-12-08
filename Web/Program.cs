using System.Net;
using System.Text;
using System.Text.Json;

namespace WebServer;

internal static class Program
{
    private static readonly List<TodoItem> Todos = new()
    {
        new TodoItem { Id = 1, Name = "Изучить C#", Text = "Изучил синтаксис и ООП на C#", CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
        new TodoItem { Id = 2, Name = "Изучить работу с MySql без ORM", Text = "Работа с MySQL через чистый SQL", CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
        new TodoItem { Id = 3, Name = "Понять основы чистой архитектуры", Text = "Разобрался со слоями чистой архитектуры", CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
        new TodoItem { Id = 4, Name = "Освоить HttpListener", Text = "Настроил HttpListener и роутинг", CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
        new TodoItem { Id = 5, Name = "Разобраться с авторизацией", Text = "Сделал авторизацию и токены", CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
        new TodoItem { Id = 6, Name = "Освоить Postman", Text = "Тестировал API в Postman", CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
    };

    private static readonly HttpClient Http = new();

    public static async Task Main(string[] args)
    {
        int port = args.Length > 0 && int.TryParse(args[0], out int p) ? p : 8080;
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
            Console.Error.WriteLine("Не удалось запустить сервер на порту " + port + " (" + ex.Message + ")");
            Console.Error.WriteLine("Если ты не администратор, добавь разрешение и запусти снова:");
            Console.Error.WriteLine("  netsh http add urlacl url=http://*:" + port + "/ user=Все");
            return;
        }
        Console.WriteLine("Сайт открывается через POST-запрос:");
        Console.WriteLine("  http://localhost:" + port + "/");
        Console.WriteLine("Пример POST:");
        Console.WriteLine("  curl -X POST http://localhost:" + port + "/");
        Console.WriteLine("Жду запросы... (Ctrl+C для выхода)");

        while (true)
        {
            try
            {
                var context = await listener.GetContextAsync();
                _ = Task.Run(() => Handle(context));
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Ошибка приёма запроса: " + ex.Message);
            }
        }
    }

    private static async Task Handle(HttpListenerContext context)
    {
        var request = context.Request;
        var response = context.Response;

        try
        {
            string path = request.Url?.AbsolutePath ?? "/";
            string method = request.HttpMethod;

            Console.WriteLine($"{DateTime.Now:HH:mm:ss} {method} {path}");

            if (method == "POST" && path == "/")
            {
                await ServeSite(response);
                return;
            }

            if (path.StartsWith("/api/"))
            {
                await HandleApi(context);
                return;
            }

            if (method == "GET" && (path == "/index.html" || path == "/"))
            {
                await ServeSite(response);
                return;
            }

            await WriteText(response, 404, "text/plain; charset=utf-8", "Не найдено. POST / — сайт, /api/auth — вход, /api/todos — задачи.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Ошибка обработки: " + ex.Message);
            try { await WriteText(response, 500, "text/plain; charset=utf-8", "Ошибка сервера"); }
            catch { }
        }
        finally
        {
            response.Close();
        }
    }

    private static async Task ServeSite(HttpListenerResponse response)
    {
        string html = await EmbeddedSite.GetHtmlAsync();
        byte[] body = Encoding.UTF8.GetBytes(html);
        response.ContentType = "text/html; charset=utf-8";
        response.ContentLength64 = body.Length;
        await response.OutputStream.WriteAsync(body);
    }

    private static async Task HandleApi(HttpListenerContext context)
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
                await WriteJson(response, 400, new { error = "Неверный формат JSON" });
                return;
            }

            if (dto.Login == "adm" && dto.Password == "321321mistral")
            {
                await WriteJson(response, 200, new { token = "demo-token-" + Guid.NewGuid().ToString("N"), login = dto.Login });
            }
            else
            {
                await WriteJson(response, 401, new { error = "Неверный логин или пароль" });
            }
            return;
        }

        if (path == "/api/todos" && method == "GET")
        {
            if (!IsAuthed(request))
            {
                await WriteJson(response, 401, new { error = "Нужен токен. Заголовок Authorization: Bearer <token>" });
                return;
            }
            await WriteJson(response, 200, Todos);
            return;
        }

        if (path == "/api/todos" && method == "POST")
        {
            if (!IsAuthed(request))
            {
                await WriteJson(response, 401, new { error = "Нужен токен" });
                return;
            }
            TodoDto? dto = SafeDeserialize<TodoDto>(bodyText);
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name))
            {
                await WriteJson(response, 400, new { error = "Поле name обязательно" });
                return;
            }
            var item = new TodoItem
            {
                Id = Todos.Count > 0 ? Todos.Max(t => t.Id) + 1 : 1,
                Name = dto.Name.Trim(),
                Text = dto.Text ?? "",
                CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            Todos.Add(item);
            await WriteJson(response, 201, item);
            return;
        }

        if (path.StartsWith("/api/todos/") && method == "PUT" && int.TryParse(path.AsSpan("/api/todos/".Length).ToString(), out int updId))
        {
            if (!IsAuthed(request))
            {
                await WriteJson(response, 401, new { error = "Нужен токен" });
                return;
            }
            TodoDto? dto = SafeDeserialize<TodoDto>(bodyText);
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name))
            {
                await WriteJson(response, 400, new { error = "Поле name обязательно" });
                return;
            }
            var existing = Todos.FirstOrDefault(t => t.Id == updId);
            if (existing == null)
            {
                await WriteJson(response, 404, new { error = "Задача не найдена" });
                return;
            }
            existing.Name = dto.Name.Trim();
            existing.Text = dto.Text ?? "";
            await WriteJson(response, 200, existing);
            return;
        }

        if (path.StartsWith("/api/todos/") && method == "DELETE" && int.TryParse(path.AsSpan("/api/todos/".Length).ToString(), out int delId))
        {
            if (!IsAuthed(request))
            {
                await WriteJson(response, 401, new { error = "Нужен токен" });
                return;
            }
            int removed = Todos.RemoveAll(t => t.Id == delId);
            if (removed == 0)
            {
                await WriteJson(response, 404, new { error = "Задача не найдена" });
                return;
            }
            await WriteJson(response, 200, new { ok = true });
            return;
        }

        await WriteJson(response, 404, new { error = "API не найдено" });
    }

    private static bool IsAuthed(HttpListenerRequest request)
    {
        string auth = request.Headers["Authorization"] ?? "";
        return auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) && auth.Length > 7;
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private static T? SafeDeserialize<T>(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        catch
        {
            return default;
        }
    }

    private static async Task WriteJson(HttpListenerResponse response, int status, object payload)
    {
        string json = JsonSerializer.Serialize(payload, JsonOptions);
        byte[] body = Encoding.UTF8.GetBytes(json);
        response.StatusCode = status;
        response.ContentType = "application/json; charset=utf-8";
        response.ContentLength64 = body.Length;
        await response.OutputStream.WriteAsync(body);
    }

    private static async Task WriteText(HttpListenerResponse response, int status, string contentType, string text)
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

    public sealed class TodoItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Text { get; set; } = "";
        public string CreatedAt { get; set; } = "";
    }
}