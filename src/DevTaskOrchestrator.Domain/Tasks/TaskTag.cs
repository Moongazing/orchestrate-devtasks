using DevTaskOrchestrator.Domain.Common;

namespace DevTaskOrchestrator.Domain.Tasks;

public sealed class TaskTag : Entity<int>
{
    public string Name { get; private set; }

    private readonly List<TaskItem> _tasks = new();
    public IReadOnlyCollection<TaskItem> Tasks => _tasks.AsReadOnly();

    private TaskTag() : base(default)
    {
        Name = string.Empty;
    }

    private TaskTag(int id, string name) : base(id)
    {
        Name = name;
    }

    public static TaskTag CreateNew(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tag name cannot be empty.", nameof(name));

        var normalized = name.Trim().ToLowerInvariant();
        return new TaskTag(default, normalized);
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Tag name cannot be empty.", nameof(newName));

        Name = newName.Trim().ToLowerInvariant();
    }

    internal void AttachTask(TaskItem task)
    {
        if (!_tasks.Contains(task))
            _tasks.Add(task);
    }
}
