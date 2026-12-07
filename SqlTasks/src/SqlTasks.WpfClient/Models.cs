namespace SqlTasks.WpfClient;

public record LoginResponse(string Token, string Username);

public record MessageResponse(string Message);

public record TaskDto(int Id, string Title, int TopicId, string TopicName, bool IsDone, DateTime CreatedAt);

public record TopicDto(int Id, string Name, string Description);

public class TaskRow
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public int TopicId { get; init; }
    public string TopicName { get; init; } = string.Empty;
    public bool IsDone { get; init; }
    public DateTime CreatedAt { get; init; }

    public string StatusText => IsDone ? "Выполнена" : "Активна";

    public static TaskRow From(TaskDto task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        TopicId = task.TopicId,
        TopicName = task.TopicName,
        IsDone = task.IsDone,
        CreatedAt = task.CreatedAt
    };
}
