using DevTaskOrchestrator.Application.Abstractions;
using DevTaskOrchestrator.Application.Contracts;
using DevTaskOrchestrator.Application.Tools;
using MediatR;

namespace DevTaskOrchestrator.Application.Features.Tasks.Commands.Create;

public sealed record CreateTaskCommand(
    string Title,
    string? Description,
    string WorkspaceName,
    string? Priority,
    DateTimeOffset? DueDate,
    string? Tags,
    string? CreatedByUserId) : IRequest<TaskDto>;

public sealed class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, TaskDto>
{
    private readonly TaskTools _taskTools;

    public CreateTaskCommandHandler(TaskTools taskTools)
    {
        _taskTools = taskTools;
    }

    public async Task<TaskDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var dueIso = request.DueDate?.ToString("o");

        var dto = await _taskTools.CreateTaskAsync(
            title: request.Title,
            description: request.Description,
            dueDateIso: dueIso,
            priority: request.Priority,
            workspace: request.WorkspaceName,
            tags: request.Tags,
            createdByUserId: request.CreatedByUserId);

        return dto;
    }
}
