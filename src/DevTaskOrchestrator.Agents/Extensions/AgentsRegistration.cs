using DevTaskOrchestrator.Agents.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace DevTaskOrchestrator.Agents.Extensions;

public static class AgentsRegistration
{
    public static IServiceCollection AddAgents(this IServiceCollection services, IConfiguration configuration)
    {
        // Manual bind instead of Configure<> to avoid missing configuration binder extensions.
        var openAiOptions = new OpenAIOptions();
        configuration.GetSection("OpenAI").Bind(openAiOptions);
        services.AddSingleton<IOptions<OpenAIOptions>>(Options.Create(openAiOptions));

        services.AddSingleton<DevTaskPlanner>();

        return services;
    }
}
