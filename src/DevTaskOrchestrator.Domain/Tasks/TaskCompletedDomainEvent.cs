using DevTaskOrchestrator.Domain.Common;

namespace DevTaskOrchestrator.Domain.Tasks;

public sealed class TaskCompletedDomainEvent : DomainEvent
{
    public Guid TaskId { get; }
    public Guid WorkspaceId { get; }

    public TaskCompletedDomainEvent(Guid taskId, Guid workspaceId)
    {
        TaskId = taskId;
        WorkspaceId = workspaceId;
    }
}
