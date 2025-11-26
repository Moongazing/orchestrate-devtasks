using Carter;
using DevTaskOrchestrator.Application.Contracts;
using DevTaskOrchestrator.Application.Features.Tasks.Commands.Create;
using DevTaskOrchestrator.Application.Features.Tasks.Complete;
using DevTaskOrchestrator.Application.Features.Tasks.GetList;
using MediatR;

namespace DevTaskOrchestrator.Api.Features.Tasks;

public sealed class TasksModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tasks");

        group.MapPost("/", async (CreateTaskRequest req, ISender sender, CancellationToken ct) =>
        {
            var cmd = new CreateTaskCommand(
                Title: req.Title,
                Description: req.Description,
                WorkspaceName: req.Workspace ?? "default",
                Priority: req.Priority?.ToString(),
                DueDate: req.DueDate,
                Tags: req.Tags,
                CreatedByUserId: req.CreatedByUserId);

            var dto = await sender.Send(cmd, ct);
            return Results.Created($"/api/tasks/{dto.Id}", dto);
        })
        .WithName("CreateTask")
        .WithTags("Tasks");

        group.MapGet("/", async (
            string? workspace,
            string? status,
            string? search,
            string? minPriority,
            DateTimeOffset? dueBefore,
            ISender sender,
            CancellationToken ct) =>
        {
            var query = new GetTasksQuery(
                Workspace: workspace,
                Status: status,
                Search: search,
                MinPriority: minPriority,
                DueBefore: dueBefore);

            var list = await sender.Send(query, ct);
            return Results.Ok(list);
        })
        .WithName("GetTasks")
        .WithTags("Tasks");

        group.MapPost("/{id:guid}/complete", async (
            Guid id,
            string? workspace,
            ISender sender,
            CancellationToken ct) =>
        {
            var cmd = new CompleteTaskCommand(
                TaskId: id,
                Workspace: workspace);

            var dto = await sender.Send(cmd, ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        })
        .WithName("CompleteTask")
        .WithTags("Tasks");
    }
}
