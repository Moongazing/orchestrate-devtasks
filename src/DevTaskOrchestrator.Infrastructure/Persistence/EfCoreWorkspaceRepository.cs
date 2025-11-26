using DevTaskOrchestrator.Application.Abstractions;
using DevTaskOrchestrator.Domain.Workspaces;
using Microsoft.EntityFrameworkCore;

namespace DevTaskOrchestrator.Infrastructure.Persistence;

public sealed class EfCoreWorkspaceRepository : IWorkspaceRepository
{
    private readonly DevTaskDbContext _db;

    public EfCoreWorkspaceRepository(DevTaskDbContext db)
    {
        _db = db;
    }

    public async Task<Workspace> GetOrCreateAsync(string name, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Workspace name cannot be empty.", nameof(name));

        var normalized = name.Trim();

        var existing = await _db.Workspaces
            .FirstOrDefaultAsync(w => w.Name == normalized, ct);

        if (existing is not null)
            return existing;

        var workspace = Workspace.Create(normalized, description: null);

        _db.Workspaces.Add(workspace);
        await _db.SaveChangesAsync(ct);

        return workspace;
    }

    public Task<Workspace?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Workspaces.FirstOrDefaultAsync(w => w.Id == id, ct);
}
