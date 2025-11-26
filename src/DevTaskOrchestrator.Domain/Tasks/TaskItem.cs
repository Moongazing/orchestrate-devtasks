using DevTaskOrchestrator.Domain.Common;
using DevTaskOrchestrator.Domain.Workspaces;

namespace DevTaskOrchestrator.Domain.Tasks;

public sealed class TaskItem : AggregateRoot<Guid>
{
    private readonly List<TaskTag> _tags = new();
    private readonly List<TaskComment> _comments = new();
    public Guid WorkspaceId { get; private set; }

    public string Title { get; private set; } = default!;
    public string? Description { get; private set; }

    public TaskPriority Priority { get; private set; } = TaskPriority.Normal;
    public TaskStatus Status { get; private set; } = TaskStatus.Open;

    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? StartedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public DateTimeOffset? DueDate { get; private set; }

    public string? CreatedByUserId { get; private set; }
    public string? AssignedToUserId { get; private set; }

    public TimeSpan? EstimatedDuration { get; private set; }
    public TimeSpan? ActualDuration { get; private set; }

    public IReadOnlyCollection<TaskTag> Tags => _tags.AsReadOnly();
    public IReadOnlyCollection<TaskComment> Comments => _comments.AsReadOnly();

    private TaskItem() { }

    private TaskItem(
        Guid id,
        Guid workspaceId,
        string title,
        string? description,
        TaskPriority priority,
        DateTimeOffset? dueDate,
        string? createdByUserId) : base(id)
    {
        WorkspaceId = workspaceId;
        Title = title;
        Description = description;
        Priority = priority;
        DueDate = dueDate;
        CreatedByUserId = createdByUserId;
        Status = TaskStatus.Open;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static TaskItem Create(
        Workspace workspace,
        string title,
        string? description,
        TaskPriority priority,
        DateTimeOffset? dueDate,
        string? createdByUserId)
    {
        if (workspace is null)
            throw new ArgumentNullException(nameof(workspace));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title cannot be empty.", nameof(title));

        var task = new TaskItem(
            id: Guid.NewGuid(),
            workspaceId: workspace.Id,
            title: title.Trim(),
            description: string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            priority: priority,
            dueDate: dueDate,
            createdByUserId: string.IsNullOrWhiteSpace(createdByUserId) ? null : createdByUserId.Trim());

        workspace.AttachTask(task);

        task.AddDomainEvent(new TaskCreatedDomainEvent(task.Id, task.WorkspaceId));

        return task;
    }

    public void ChangeTitle(string newTitle)
    {
        if (string.IsNullOrWhiteSpace(newTitle))
            throw new ArgumentException("Task title cannot be empty.", nameof(newTitle));

        Title = newTitle.Trim();
    }

    public void ChangeDescription(string? description)
    {
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    public void SetDueDate(DateTimeOffset? dueDate)
    {
        DueDate = dueDate;
    }

    public void Reprioritize(TaskPriority newPriority)
    {
        if (Priority == newPriority) return;

        Priority = newPriority;
        AddDomainEvent(new TaskReprioritizedDomainEvent(Id, newPriority));
    }

    public void AssignTo(string? userId)
    {
        AssignedToUserId = string.IsNullOrWhiteSpace(userId) ? null : userId.Trim();
    }

    public void Start()
    {
        if (Status is TaskStatus.Done or TaskStatus.Archived)
            throw new InvalidOperationException("Cannot start a completed or archived task.");

        if (Status != TaskStatus.InProgress)
        {
            Status = TaskStatus.InProgress;
            StartedAt = DateTimeOffset.UtcNow;
        }
    }

    public void Complete()
    {
        if (Status == TaskStatus.Done)
            return;

        Status = TaskStatus.Done;
        CompletedAt = DateTimeOffset.UtcNow;

        if (StartedAt.HasValue)
            ActualDuration = CompletedAt - StartedAt;

        AddDomainEvent(new TaskCompletedDomainEvent(Id, WorkspaceId));
    }

    public void Reopen()
    {
        if (Status != TaskStatus.Done && Status != TaskStatus.Archived)
            return;

        Status = TaskStatus.Open;
        CompletedAt = null;
        ActualDuration = null;
    }

    public void Archive()
    {
        Status = TaskStatus.Archived;
    }

    public void SetEstimate(TimeSpan? estimate)
    {
        if (estimate.HasValue && estimate.Value < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(estimate), "Estimate cannot be negative.");

        EstimatedDuration = estimate;
    }

    public void AddTag(TaskTag tag)
    {
        if (tag is null) throw new ArgumentNullException(nameof(tag));
        if (_tags.Contains(tag)) return;

        _tags.Add(tag);
        tag.AttachTask(this);
    }

    public void RemoveTag(TaskTag tag)
    {
        if (tag is null) throw new ArgumentNullException(nameof(tag));
        _tags.Remove(tag);
    }

    public TaskComment AddComment(string author, string message)
    {
        var comment = TaskComment.Create(Id, author, message);
        _comments.Add(comment);
        return comment;
    }

    public void RemoveComment(TaskComment comment)
    {
        if (comment is null) throw new ArgumentNullException(nameof(comment));
        _comments.Remove(comment);
    }

    public override string ToString()
    {
        var status = Status.ToString();
        var priority = Priority.ToString();
        var due = DueDate?.ToString("u") ?? "-";
        return $"[{status}] ({priority}) {Title} (Workspace: {WorkspaceId}, Id: {Id}, Due: {due})";
    }
}
