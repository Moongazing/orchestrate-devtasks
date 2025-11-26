using DevTaskOrchestrator.Domain.Common;

namespace DevTaskOrchestrator.Domain.Tasks;

public sealed class TaskComment : Entity<Guid>
{
    public Guid TaskId { get; private set; }
    public string Author { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    private TaskComment() { }

    private TaskComment(Guid id, Guid taskId, string author, string message) : base(id)
    {
        TaskId = taskId;
        Author = author;
        Message = message;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static TaskComment Create(Guid taskId, string author, string message)
    {
        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("Author cannot be empty.", nameof(author));
        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Message cannot be empty.", nameof(message));

        return new TaskComment(Guid.NewGuid(), taskId, author.Trim(), message.Trim());
    }
}
