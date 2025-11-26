using Carter;
using DevTaskOrchestrator.Agents.Extensions;
using DevTaskOrchestrator.Application.Extensions;
using DevTaskOrchestrator.Infrastructure.Extensions;
using DevTaskOrchestrator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(o =>
{
    o.TimestampFormat = "HH:mm:ss ";
    o.SingleLine = true;
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAgents(builder.Configuration);
builder.Services.AddCarter();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DevTaskDbContext>();
    await db.Database.MigrateAsync();
}



app.UseHttpsRedirection();

app.MapCarter();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
   .WithName("Health");

app.Run();
