using DevTaskOrchestrator.Domain.Tasks;

namespace DevTaskOrchestrator.Application.Abstractions;

public interface ITaskRepository
{
    Task<TaskItem> AddAsync(TaskItem task, IEnumerable<string>? tags, CancellationToken ct = default);

    Task<IReadOnlyList<TaskItem>> ListAsync(
        string? workspaceName,
        string? statusFilter,
        string? textFilter,
        TaskPriority? minPriority,
        DateTimeOffset? dueBefore,
        CancellationToken ct = default);

    Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<TaskItem?> CompleteAsync(Guid id, CancellationToken ct = default);
}
