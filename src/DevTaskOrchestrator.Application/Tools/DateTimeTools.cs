using System.ComponentModel;

namespace DevTaskOrchestrator.Application.Tools;

public sealed class DateTimeTools
{
    [Description("Get the current local time in the specified time zone.")]
    public Task<string> GetCurrentTimeAsync(
        [Description("IANA time zone id, e.g. 'Europe/Istanbul'. If null, uses 'Europe/Istanbul'.")]
        string? timeZoneId = null)
    {
        timeZoneId ??= "Europe/Istanbul";

        TimeZoneInfo tz;
        try
        {
            tz = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch
        {
            tz = TimeZoneInfo.Utc;
        }

        var now = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, tz);
        var formatted = $"{now:yyyy-MM-dd HH:mm} ({tz.DisplayName})";

        return Task.FromResult(formatted);
    }
}
