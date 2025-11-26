using Carter;
using DevTaskOrchestrator.Agents;
using DevTaskOrchestrator.Application.Contracts;

namespace DevTaskOrchestrator.Api.Features.Chat;

public sealed class ChatModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/chat");

        group.MapPost("/", async (ChatRequest request, DevTaskPlanner planner, CancellationToken ct) =>
        {
            var replyText = await planner.ChatAsync(
                message: request.Message,
                workspace: request.Workspace,
                userId: request.UserId,
                ct: ct);

            var response = new ChatResponse(
                Reply: replyText,
                Workspace: request.Workspace,
                UserId: request.UserId);

            return Results.Ok(response);
        })
        .WithName("ChatWithPlanner")
        .WithTags("Chat");
    }
}
