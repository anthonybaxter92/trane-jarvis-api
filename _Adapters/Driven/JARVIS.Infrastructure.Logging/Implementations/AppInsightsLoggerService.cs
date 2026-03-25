using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;
using JARVIS.Infrastructure.Logging.Contracts;

namespace JARVIS.Infrastructure.Logging.Implementations;

/// <summary>
/// AppInsightsLoggerService
/// </summary>
public class AppInsightsLoggerService : ILoggerService
{
    private readonly TelemetryClient _telemetryClient;

    public AppInsightsLoggerService(TelemetryClient telemetryClient)
    {
        _telemetryClient = telemetryClient;
    }

    public void LogInformation(string message)
    {
        //_telemetryClient.TrackTrace(message, SeverityLevel.Information);
    }

    public void LogWarning(string message)
    {
        //_telemetryClient.TrackTrace(message, SeverityLevel.Warning);
    }

    public void LogError(string message, Exception ex = null!)
    {
        //_telemetryClient.TrackException(ex, new Dictionary<string, string> { { "Message", message } });
    }
}
