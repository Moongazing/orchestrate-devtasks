using DevTaskOrchestrator.Application.Abstractions;
using DevTaskOrchestrator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DevTaskOrchestrator.Infrastructure.Extensions;

public static class InfrastructureRegistration
{
    /// <summary>
    /// Registers EF Core PostgreSQL DbContext and repository implementations.
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connStr = configuration.GetSection("Database")["ConnectionString"];

        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        services.AddDbContext<DevTaskDbContext>(options =>
        {
            options.UseNpgsql(connStr);
        });

        services.AddScoped<ITaskRepository, EfCoreTaskRepository>();
        services.AddScoped<IWorkspaceRepository, EfCoreWorkspaceRepository>();

        return services;
    }
}
