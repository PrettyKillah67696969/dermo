using SqlTasks.Domain.Entities;

namespace SqlTasks.Domain.Repositories;

public interface ITaskRepository
{
    Task<IReadOnlyList<TaskItem>> GetByUserAsync(int userId, CancellationToken cancellationToken = default);
    Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(TaskItem task, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(TaskItem task, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, int userId, CancellationToken cancellationToken = default);
}
