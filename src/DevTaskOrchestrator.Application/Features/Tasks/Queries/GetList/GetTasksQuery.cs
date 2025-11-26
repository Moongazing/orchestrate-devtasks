using DevTaskOrchestrator.Application.Contracts;
using DevTaskOrchestrator.Application.Tools;
using MediatR;

namespace DevTaskOrchestrator.Application.Features.Tasks.GetList;

public sealed record GetTasksQuery(
    string? Workspace,
    string? Status,
    string? Search,
    string? MinPriority,
    DateTimeOffset? DueBefore) : IRequest<IReadOnlyList<TaskDto>>;

public sealed class GetTasksQueryHandler : IRequestHandler<GetTasksQuery, IReadOnlyList<TaskDto>>
{
    private readonly TaskTools _taskTools;

    public GetTasksQueryHandler(TaskTools taskTools)
    {
        _taskTools = taskTools;
    }

    public async Task<IReadOnlyList<TaskDto>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
    {
        var dueIso = request.DueBefore?.ToString("o");

        var result = await _taskTools.ListTasksAsync(
            workspace: request.Workspace,
            statusFilter: request.Status,
            textFilter: request.Search,
            minPriority: request.MinPriority,
            dueBeforeIso: dueIso);

        return result;
    }
}
