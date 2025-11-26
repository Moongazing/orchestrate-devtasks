namespace DevTaskOrchestrator.Application.Contracts;

public sealed record ChatResponse(
    string Reply,
    string? Workspace = null,
    string? UserId = null);
