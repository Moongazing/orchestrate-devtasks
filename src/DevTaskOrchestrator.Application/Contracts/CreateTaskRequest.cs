using DevTaskOrchestrator.Domain.Tasks;

namespace DevTaskOrchestrator.Application.Contracts;

public sealed record CreateTaskRequest(
    string Title,
    string? Description,
    string? Workspace,
    TaskPriority? Priority,
    DateTimeOffset? DueDate,
    string? Tags,
    string? CreatedByUserId);
