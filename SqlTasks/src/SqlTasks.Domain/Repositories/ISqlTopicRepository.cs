using SqlTasks.Domain.Entities;

namespace SqlTasks.Domain.Repositories;

public interface ISqlTopicRepository
{
    Task<IReadOnlyList<SqlTopic>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<SqlTopic?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
