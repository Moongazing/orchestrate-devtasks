using System.ComponentModel;
using DevTaskOrchestrator.Application.Abstractions;
using DevTaskOrchestrator.Application.Contracts;
using DevTaskOrchestrator.Domain.Tasks;
using DevTaskOrchestrator.Domain.Workspaces;
using Microsoft.Extensions.Logging;
using TaskStatus = DevTaskOrchestrator.Domain.Tasks.TaskStatus;

namespace DevTaskOrchestrator.Application.Tools;

public sealed class TaskTools
{
    private readonly ITaskRepository _tasks;
    private readonly IWorkspaceRepository _workspaces;
    private readonly ILogger<TaskTools> _logger;

    public TaskTools(
        ITaskRepository tasks,
        IWorkspaceRepository workspaces,
        ILogger<TaskTools> logger)
    {
        _tasks = tasks;
        _workspaces = workspaces;
        _logger = logger;
    }

    [Description("Create a new dev task with optional workspace, tags, and due date.")]
    public async Task<TaskDto> CreateTaskAsync(
        [Description("Short, human-readable title of the task.")] string title,
        [Description("Optional longer description or context for the task.")] string? description,
        [Description("Optional due date in ISO-8601 format, e.g. '2025-11-18T10:00:00+03:00'.")] string? dueDateIso,
        [Description("Optional priority: Low, Normal, High, Critical. Default=Normal.")] string? priority,
        [Description("Logical workspace/project name, e.g. 'LicenseManager', 'Planovo'. Default='default'.")] string? workspace,
        [Description("Comma-separated tags, e.g. 'backend, billing, bug'.")] string? tags,
        [Description("Optional id of the user that created this task.")] string? createdByUserId)
    {
        var wsName = string.IsNullOrWhiteSpace(workspace) ? "default" : workspace.Trim();
        Workspace ws = await _workspaces.GetOrCreateAsync(wsName);

        var parsedPriority = TaskPriority.Normal;
        if (!string.IsNullOrWhiteSpace(priority) &&
            Enum.TryParse<TaskPriority>(priority, ignoreCase: true, out var parsed))
        {
            parsedPriority = parsed;
        }

        DateTimeOffset? dueDate = null;
        if (!string.IsNullOrWhiteSpace(dueDateIso) &&
            DateTimeOffset.TryParse(dueDateIso, out var parsedDue))
        {
            dueDate = parsedDue;
        }

        var task = TaskItem.Create(
            workspace: ws,
            title: title,
            description: description,
            priority: parsedPriority,
            dueDate: dueDate,
            createdByUserId: createdByUserId);

        var tagList = string.IsNullOrWhiteSpace(tags)
            ? null
            : tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var saved = await _tasks.AddAsync(task, tagList);

        _logger.LogInformation("Created task {TaskId} ({Title}) in workspace {Workspace} with priority {Priority}",
            saved.Id, saved.Title, ws.Name, saved.Priority);

        return MapToDto(saved, ws.Name);
    }


    [Description("List tasks with optional filters like workspace, status, text, min priority and due-before.")]
    public async Task<IReadOnlyList<TaskDto>> ListTasksAsync(
        [Description("Optional workspace filter, e.g. 'LicenseManager'.")] string? workspace,
        [Description("Optional status filter: 'open', 'inprogress', 'done', 'archived', 'active', 'completed'.")] string? statusFilter,
        [Description("Optional text search in title/description.")] string? textFilter,
        [Description("Optional minimum priority: Low, Normal, High, Critical.")] string? minPriority,
        [Description("Optional ISO-8601 date; only tasks with due date <= this are returned.")] string? dueBeforeIso)
    {
        TaskPriority? minPrio = null;
        if (!string.IsNullOrWhiteSpace(minPriority) &&
            Enum.TryParse<TaskPriority>(minPriority, ignoreCase: true, out var parsedPriority))
        {
            minPrio = parsedPriority;
        }

        DateTimeOffset? dueBefore = null;
        if (!string.IsNullOrWhiteSpace(dueBeforeIso) &&
            DateTimeOffset.TryParse(dueBeforeIso, out var parsedDue))
        {
            dueBefore = parsedDue;
        }

        var list = await _tasks.ListAsync(
            workspaceName: workspace,
            statusFilter: statusFilter,
            textFilter: textFilter,
            minPriority: minPrio,
            dueBefore: dueBefore);

        return list
            .Select(t => MapToDto(t, workspace ?? "default"))
            .ToList();
    }

    [Description("Get detailed info for a single task by id.")]
    public async Task<TaskDto?> GetTaskAsync(
        [Description("The task identifier.")] Guid taskId,
        [Description("Optional workspace (for display purposes).")] string? workspace = null)
    {
        var task = await _tasks.GetByIdAsync(taskId);
        if (task is null) return null;

        var wsName = workspace ?? "unknown";
        return MapToDto(task, wsName);
    }

    [Description("Mark a task as completed by its id.")]
    public async Task<TaskDto?> CompleteTaskAsync(
        [Description("The task identifier.")] Guid taskId,
        [Description("Optional workspace (for display purposes).")] string? workspace = null)
    {
        var updated = await _tasks.CompleteAsync(taskId);
        if (updated is null)
        {
            _logger.LogWarning("Completion requested for unknown task {TaskId}", taskId);
            return null;
        }

        var wsName = workspace ?? "unknown";
        _logger.LogInformation("Completed task {TaskId}", updated.Id);

        return MapToDto(updated, wsName);
    }


    private static TaskDto MapToDto(TaskItem task, string workspaceName)
    {
        var isCompleted = task.Status == TaskStatus.Done;

        return new TaskDto(
            Id: task.Id,
            Title: task.Title,
            Description: task.Description,
            Workspace: workspaceName,
            Priority: task.Priority,
            Status: task.Status.ToString(),
            IsCompleted: isCompleted,
            CreatedAt: task.CreatedAt,
            StartedAt: task.StartedAt,
            CompletedAt: task.CompletedAt,
            DueDate: task.DueDate,
            AssignedToUserId: task.AssignedToUserId,
            EstimatedDuration: task.EstimatedDuration,
            ActualDuration: task.ActualDuration,
            Tags: task.Tags.Select(t => t.Name).ToList()
        );
    }
}
