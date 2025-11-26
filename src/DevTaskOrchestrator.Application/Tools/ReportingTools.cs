using System.ComponentModel;
using System.Text;
using DevTaskOrchestrator.Application.Abstractions;
using DevTaskOrchestrator.Domain.Tasks;
using TaskStatus = DevTaskOrchestrator.Domain.Tasks.TaskStatus;

namespace DevTaskOrchestrator.Application.Tools;

public sealed class ReportingTools
{
    private readonly ITaskRepository _tasks;

    public ReportingTools(ITaskRepository tasks)
    {
        _tasks = tasks;
    }

    [Description("Generate a daily stand-up style summary for a given workspace.")]
    public async Task<string> GenerateDailySummaryAsync(
        [Description("Workspace name, e.g. 'LicenseManager'. Default='default'.")] string? workspace,
        [Description("Optional ISO date (only tasks created or completed on that date are considered). If null, uses 'today' in Europe/Istanbul.")] string? dateIso)
    {
        DateTimeOffset targetDay;
        if (!string.IsNullOrWhiteSpace(dateIso) &&
            DateTimeOffset.TryParse(dateIso, out var parsed))
        {
            targetDay = parsed.Date;
        }
        else
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
            targetDay = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, tz).Date;
        }

        var ws = string.IsNullOrWhiteSpace(workspace) ? "default" : workspace.Trim();

        var allTasks = await _tasks.ListAsync(
            workspaceName: ws,
            statusFilter: null,
            textFilter: null,
            minPriority: null,
            dueBefore: null);

        var doneToday = allTasks
            .Where(t => t.CompletedAt?.Date == targetDay.Date)
            .ToList();

        var createdToday = allTasks
            .Where(t => t.CreatedAt.Date == targetDay.Date && !doneToday.Select(d => d.Id).Contains(t.Id))
            .ToList();

        var remaining = allTasks
            .Where(t => t.Status != TaskStatus.Done && t.Status != TaskStatus.Archived)
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine($"Daily Summary for workspace '{ws}' – {targetDay:yyyy-MM-dd}");
        sb.AppendLine(new string('-', 60));

        sb.AppendLine("✅ Completed today:");
        if (doneToday.Count == 0)
            sb.AppendLine("  • (no tasks completed)");
        else
        {
            foreach (var t in doneToday)
                sb.AppendLine($"  • {t.Title} (Priority: {t.Priority}, Id: {t.Id})");
        }

        sb.AppendLine();
        sb.AppendLine("🆕 Created today:");
        if (createdToday.Count == 0)
            sb.AppendLine("  • (no tasks created)");
        else
        {
            foreach (var t in createdToday)
                sb.AppendLine($"  • {t.Title} (Priority: {t.Priority}, Id: {t.Id})");
        }

        sb.AppendLine();
        sb.AppendLine("📌 Still open:");
        if (remaining.Count == 0)
            sb.AppendLine("  • (no open tasks)");
        else
        {
            foreach (var t in remaining)
            {
                var due = t.DueDate is null ? "-" : t.DueDate.Value.ToString("u");
                sb.AppendLine($"  • {t.Title} (Status: {t.Status}, Priority: {t.Priority}, Due: {due}, Id: {t.Id})");
            }
        }

        return sb.ToString();
    }
}
