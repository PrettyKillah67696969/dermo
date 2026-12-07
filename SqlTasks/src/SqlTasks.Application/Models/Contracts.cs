namespace SqlTasks.Application.Models;

public record LoginRequest(string? Username, string? Password);

public record LoginResult(string Token, string Username);

public record TaskDto(int Id, string Title, int TopicId, string TopicName, bool IsDone, DateTime CreatedAt);

public record TopicDto(int Id, string Name, string Description);

public record CreateTaskRequest(string? Title, int TopicId);

public record UpdateTaskRequest(string? Title, int TopicId, bool IsDone);
