using DevTaskOrchestrator.Domain.Common;
using DevTaskOrchestrator.Domain.Tasks;

namespace DevTaskOrchestrator.Domain.Workspaces;

public sealed class Workspace : AggregateRoot<Guid>
{
    private readonly List<TaskItem> _tasks = new();

    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }

    public IReadOnlyCollection<TaskItem> Tasks => _tasks.AsReadOnly();

    private Workspace() { }

    private Workspace(Guid id, string name, string? description) : base(id)
    {
        Name = name;
        Description = description;
    }

    public static Workspace Create(string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Workspace name cannot be empty.", nameof(name));

        return new Workspace(Guid.NewGuid(), name.Trim(), description?.Trim());
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Workspace name cannot be empty.", nameof(newName));

        Name = newName.Trim();
    }

    public void ChangeDescription(string? description)
    {
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    internal void AttachTask(TaskItem task)
    {
        if (!_tasks.Contains(task))
            _tasks.Add(task);
    }
}
