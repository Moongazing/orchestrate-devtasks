using DevTaskOrchestrator.Domain.Tasks;

namespace DevTaskOrchestrator.Application.Contracts;

public sealed record TaskDto(
    Guid Id,
    string Title,
    string? Description,
    string Workspace,
    TaskPriority Priority,
    string Status,
    bool IsCompleted,
    DateTimeOffset CreatedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    DateTimeOffset? DueDate,
    string? AssignedToUserId,
    TimeSpan? EstimatedDuration,
    TimeSpan? ActualDuration,
    IReadOnlyList<string> Tags);
