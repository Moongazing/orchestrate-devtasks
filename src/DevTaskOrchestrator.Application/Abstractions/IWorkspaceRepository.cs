using DevTaskOrchestrator.Domain.Workspaces;

namespace DevTaskOrchestrator.Application.Abstractions;

public interface IWorkspaceRepository
{
    /// <summary>
    /// Get an existing workspace by name, or create it if it does not exist.
    /// </summary>
    Task<Workspace> GetOrCreateAsync(string name, CancellationToken ct = default);

    Task<Workspace?> GetByIdAsync(Guid id, CancellationToken ct = default);
}
