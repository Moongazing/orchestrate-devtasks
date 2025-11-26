using DevTaskOrchestrator.Domain.Common;

namespace DevTaskOrchestrator.Domain.Tasks;

public sealed class TaskReprioritizedDomainEvent : DomainEvent
{
    public Guid TaskId { get; }
    public TaskPriority NewPriority { get; }

    public TaskReprioritizedDomainEvent(Guid taskId, TaskPriority newPriority)
    {
        TaskId = taskId;
        NewPriority = newPriority;
    }
}
