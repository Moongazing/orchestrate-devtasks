using System.Reflection;
using DevTaskOrchestrator.Application.Tools;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace DevTaskOrchestrator.Application.Extensions;

public static class ApplicationRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(Assembly.GetExecutingAssembly());

        services.AddScoped<TaskTools>();
        services.AddScoped<DateTimeTools>();
        services.AddScoped<ReportingTools>();

        return services;
    }
}
