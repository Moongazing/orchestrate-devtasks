using DevTaskOrchestrator.Application.Abstractions;
using DevTaskOrchestrator.Domain.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskStatus = DevTaskOrchestrator.Domain.Tasks.TaskStatus;

namespace DevTaskOrchestrator.Infrastructure.Persistence;

public sealed class EfCoreTaskRepository : ITaskRepository
{
    private readonly DevTaskDbContext _db;

    public EfCoreTaskRepository(DevTaskDbContext db)
    {
        _db = db;
    }

    public async Task<TaskItem> AddAsync(
        TaskItem task,
        IEnumerable<string>? tags,
        CancellationToken ct = default)
    {
        if (tags is not null)
        {
            foreach (var tagNameRaw in tags)
            {
                var tagName = tagNameRaw.Trim().ToLowerInvariant();
                if (string.IsNullOrWhiteSpace(tagName))
                    continue;

                var tag = await _db.Tags
                    .FirstOrDefaultAsync(t => t.Name == tagName, ct);

                if (tag is null)
                {
                    tag = TaskTag.CreateNew(tagName);
                    _db.Tags.Add(tag);
                }

                task.AddTag(tag);
            }
        }

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync(ct);

        return task;
    }

    public async Task<IReadOnlyList<TaskItem>> ListAsync(
        string? workspaceName,
        string? statusFilter,
        string? textFilter,
        TaskPriority? minPriority,
        DateTimeOffset? dueBefore,
        CancellationToken ct = default)
    {
        var query = _db.Tasks
            .Include(t => t.Tags)
            .Include(t => t.Comments)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(workspaceName))
        {
            var wsName = workspaceName.Trim();

            query =
                from t in query
                join w in _db.Workspaces on t.WorkspaceId equals w.Id
                where w.Name == wsName
                select t;
        }

        if (!string.IsNullOrWhiteSpace(statusFilter))
        {
            var s = statusFilter.Trim().ToLowerInvariant();

            query = s switch
            {
                "active" or "open" => query.Where(t =>
                    t.Status == TaskStatus.Open ||
                    t.Status == TaskStatus.InProgress),

                "inprogress" or "in_progress" => query.Where(t => t.Status == TaskStatus.InProgress),

                "done" or "completed" or "closed" => query.Where(t => t.Status == TaskStatus.Done),

                "archived" => query.Where(t => t.Status == TaskStatus.Archived),

                _ => query
            };
        }

        if (!string.IsNullOrWhiteSpace(textFilter))
        {
            var tf = textFilter.Trim().ToLowerInvariant();

            query = query.Where(t =>
                t.Title.ToLower().Contains(tf) ||
                (t.Description != null && t.Description.ToLower().Contains(tf)));
        }

        if (minPriority is not null)
        {
            var min = (int)minPriority.Value;
            query = query.Where(t => (int)t.Priority >= min);
        }

        if (dueBefore is not null)
        {
            var due = dueBefore.Value;
            query = query.Where(t => t.DueDate != null && t.DueDate <= due);
        }

        query = query
            .OrderBy(t => t.Status == TaskStatus.Done || t.Status == TaskStatus.Archived) 
            .ThenBy(t => t.DueDate ?? DateTimeOffset.MaxValue);

        var list = await query.ToListAsync(ct);
        return list;
    }

    public async Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _db.Tasks
            .Include(t => t.Tags)
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == id, ct);
    }

    public async Task<TaskItem?> CompleteAsync(Guid id, CancellationToken ct = default)
    {
        var task = await _db.Tasks.FindAsync([id], ct);
        if (task is null)
            return null;

        task.Complete();
        await _db.SaveChangesAsync(ct);

        return task;
    }
}
