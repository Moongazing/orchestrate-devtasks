using DevTaskOrchestrator.Domain.Common;

namespace DevTaskOrchestrator.Domain.Tasks;

public sealed class TaskCreatedDomainEvent : DomainEvent
{
    public Guid TaskId { get; }
    public Guid WorkspaceId { get; }

    public TaskCreatedDomainEvent(Guid taskId, Guid workspaceId)
    {
        TaskId = taskId;
        WorkspaceId = workspaceId;
    }
}
