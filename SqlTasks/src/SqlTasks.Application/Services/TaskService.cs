using SqlTasks.Application.Common;
using SqlTasks.Application.Models;
using SqlTasks.Domain.Entities;
using SqlTasks.Domain.Repositories;

namespace SqlTasks.Application.Services;

public class TaskService
{
    private const int MaxTitleLength = 45;

    private readonly ITaskRepository _tasks;
    private readonly ISqlTopicRepository _topics;

    public TaskService(ITaskRepository tasks, ISqlTopicRepository topics)
    {
        _tasks = tasks;
        _topics = topics;
    }

    public async Task<IReadOnlyList<TaskDto>> GetTasksAsync(int userId, CancellationToken cancellationToken = default)
    {
        var tasks = await _tasks.GetByUserAsync(userId, cancellationToken);
        var topics = await _topics.GetAllAsync(cancellationToken);
        var topicNames = topics.ToDictionary(topic => topic.Id, topic => topic.Name);

        return tasks
            .Select(task => new TaskDto(
                task.Id,
                task.Title,
                task.SqlTopicId,
                topicNames.GetValueOrDefault(task.SqlTopicId, string.Empty),
                task.IsDone,
                task.CreatedAt))
            .ToList();
    }

    public async Task<IReadOnlyList<TopicDto>> GetTopicsAsync(CancellationToken cancellationToken = default)
    {
        var topics = await _topics.GetAllAsync(cancellationToken);
        return topics
            .Select(topic => new TopicDto(topic.Id, topic.Name, topic.Description))
            .ToList();
    }

    public async Task<TaskDto> CreateAsync(int userId, CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var title = ValidateTitle(request.Title);
        var topic = await GetTopicAsync(request.TopicId, cancellationToken);

        var task = new TaskItem
        {
            UserId = userId,
            SqlTopicId = topic.Id,
            Title = title,
            IsDone = false,
            CreatedAt = DateTime.Now
        };

        task.Id = await _tasks.CreateAsync(task, cancellationToken);
        return new TaskDto(task.Id, task.Title, task.SqlTopicId, topic.Name, task.IsDone, task.CreatedAt);
    }

    public async Task UpdateAsync(int userId, int taskId, UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var title = ValidateTitle(request.Title);
        var topic = await GetTopicAsync(request.TopicId, cancellationToken);

        var task = await _tasks.GetByIdAsync(taskId, cancellationToken);
        if (task is null || task.UserId != userId)
        {
            throw new AppException(404, "Задача не найдена.");
        }

        task.Title = title;
        task.SqlTopicId = topic.Id;
        task.IsDone = request.IsDone;

        if (!await _tasks.UpdateAsync(task, cancellationToken))
        {
            throw new AppException(404, "Задача не найдена.");
        }
    }

    public async Task DeleteAsync(int userId, int taskId, CancellationToken cancellationToken = default)
    {
        if (!await _tasks.DeleteAsync(taskId, userId, cancellationToken))
        {
            throw new AppException(404, "Задача не найдена.");
        }
    }

    private static string ValidateTitle(string? title)
    {
        var value = title?.Trim() ?? string.Empty;
        if (value.Length == 0)
        {
            throw new AppException(400, "Введите название задачи.");
        }

        if (value.Length > MaxTitleLength)
        {
            throw new AppException(400, $"Название не должно быть длиннее {MaxTitleLength} символов.");
        }

        return value;
    }

    private async Task<SqlTopic> GetTopicAsync(int topicId, CancellationToken cancellationToken)
    {
        var topic = await _topics.GetByIdAsync(topicId, cancellationToken);
        if (topic is null)
        {
            throw new AppException(400, "Выберите существующую тему.");
        }

        return topic;
    }
}
