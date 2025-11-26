using DevTaskOrchestrator.Application.Contracts;
using DevTaskOrchestrator.Application.Tools;
using MediatR;

namespace DevTaskOrchestrator.Application.Features.Tasks.Complete;

public sealed record CompleteTaskCommand(
    Guid TaskId,
    string? Workspace) : IRequest<TaskDto?>;

public sealed class CompleteTaskCommandHandler : IRequestHandler<CompleteTaskCommand, TaskDto?>
{
    private readonly TaskTools _taskTools;

    public CompleteTaskCommandHandler(TaskTools taskTools)
    {
        _taskTools = taskTools;
    }

    public async Task<TaskDto?> Handle(CompleteTaskCommand request, CancellationToken cancellationToken)
    {
        var dto = await _taskTools.CompleteTaskAsync(
            taskId: request.TaskId,
            workspace: request.Workspace);

        return dto;
    }
}
