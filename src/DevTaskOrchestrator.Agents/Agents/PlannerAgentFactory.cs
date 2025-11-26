using DevTaskOrchestrator.Agents.Configuration;
using DevTaskOrchestrator.Application.Tools;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DevTaskOrchestrator.Agents;

public sealed class DevTaskPlanner
{
    private readonly IChatClient _chatClient;
    private readonly TaskTools _taskTools;
    private readonly DateTimeTools _dateTimeTools;
    private readonly ReportingTools _reportingTools;
    private readonly ILogger<DevTaskPlanner> _logger;

    public DevTaskPlanner(IOptions<OpenAIOptions> options,
                          TaskTools taskTools,
                          DateTimeTools dateTimeTools,
                          ReportingTools reportingTools,
                          ILogger<DevTaskPlanner> logger)
    {
        _taskTools = taskTools;
        _dateTimeTools = dateTimeTools;
        _reportingTools = reportingTools;
        _logger = logger;

        var cfg = options.Value;
        if (string.IsNullOrWhiteSpace(cfg.ApiKey))
            throw new InvalidOperationException("OpenAI:ApiKey is not configured.");

        var model = string.IsNullOrWhiteSpace(cfg.Model) ? "gpt-4o-mini" : cfg.Model;

        IChatClient openAiClient =
            new OpenAI.Chat.ChatClient(model, cfg.ApiKey)
                .AsIChatClient();

        _chatClient = new ChatClientBuilder(openAiClient)
            .UseFunctionInvocation()
            .Build();

        _logger.LogInformation("DevTaskPlanner initialized with model {Model}", model);
    }

    public async Task<string> ChatAsync(
        string message,
        string? workspace,
        string? userId,
        CancellationToken ct = default)
    {
        var tools = new[]
        {
            AIFunctionFactory.Create(_taskTools.CreateTaskAsync),
            AIFunctionFactory.Create(_taskTools.ListTasksAsync),
            AIFunctionFactory.Create(_taskTools.GetTaskAsync),
            AIFunctionFactory.Create(_taskTools.CompleteTaskAsync),
            AIFunctionFactory.Create(_dateTimeTools.GetCurrentTimeAsync),
            AIFunctionFactory.Create(_reportingTools.GenerateDailySummaryAsync),
        };

        var systemPrompt =
            """
            You are a senior developer productivity assistant.

            - You help organize dev tasks, backlogs and daily work.
            - Use the provided tools to create, list or complete tasks.
            - Use the summary tool for daily/weekly stand-ups.
            - Use priorities (Low/Medium/High/Critical) and reasonable due dates.
            - Respond in the same language as the user (Turkish or English).
            """;

        if (!string.IsNullOrWhiteSpace(workspace))
        {
            systemPrompt += $"\nCurrent workspace: {workspace}.";
        }

        if (!string.IsNullOrWhiteSpace(userId))
        {
            systemPrompt += $"\nCurrent user id: {userId}.";
        }

        var messages = new List<Microsoft.Extensions.AI.ChatMessage>
        {
            new(Microsoft.Extensions.AI.ChatRole.System, systemPrompt),
            new(Microsoft.Extensions.AI.ChatRole.User, message)
        };

        var options = new Microsoft.Extensions.AI.ChatOptions
        {
            Tools = tools
        };

        var response = await _chatClient.GetResponseAsync(messages, options, ct);

        if (response is not null)
        {
            var outputTextProp = response.GetType().GetProperty("OutputText");
            if (outputTextProp is not null)
            {
                var val = outputTextProp.GetValue(response) as string;
                if (!string.IsNullOrWhiteSpace(val))
                    return val!;
            }

            var msgsProp = response.GetType().GetProperty("Messages");
            if (msgsProp is not null && msgsProp.GetValue(response) is IEnumerable<object> msgsEnum)
            {
                var aggregated = string.Join("\n", msgsEnum.Select(m => m?.ToString()).Where(s => !string.IsNullOrWhiteSpace(s)));
                if (!string.IsNullOrWhiteSpace(aggregated))
                    return aggregated;
            }
        }

        return string.Empty;
    }
}
