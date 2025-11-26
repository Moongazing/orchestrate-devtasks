namespace DevTaskOrchestrator.Application.Contracts;

public sealed record ChatRequest(
    string Message,
    string? Workspace = null,
    string? UserId = null);
