using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.ApplicationInsights.Extensibility;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Infrastructure.Logging.Implementations;
using JARVIS.Infrastructure.Logging.Configuration;
using Microsoft.ApplicationInsights;

namespace JARVIS.Infrastructure.Logging;

public static class LoggingExtensions
{
    public static IServiceCollection AddLoggingServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Configurar LoggingSettings desde appsettings.json
        var loggingSettings = configuration.GetSection("LoggingSettings").Get<LoggingSettings>();
        services.AddSingleton(loggingSettings!);

        // Obtener configuración de Application Insights desde appsettings.json
        var appInsightsConnectionString = configuration["LoggingSettings:ApplicationInsights:ConnectionString"];
        var enableTelemetry = configuration.GetValue<bool>("LoggingSettings:ApplicationInsights:EnableTelemetry");

        if (!string.IsNullOrWhiteSpace(appInsightsConnectionString) && enableTelemetry)
        {
            // Configurar TelemetryConfiguration con la ConnectionString
            var telemetryConfiguration = TelemetryConfiguration.CreateDefault();
            telemetryConfiguration.ConnectionString = appInsightsConnectionString;

            // Registrar TelemetryClient
            services.AddSingleton(telemetryConfiguration);
            services.AddSingleton<TelemetryClient>(sp => new TelemetryClient(telemetryConfiguration));

            // Registrar AppInsightsLoggerService
            services.AddSingleton<ILoggerService, AppInsightsLoggerService>();
        }
        else
        {
            // Registrar FileLoggerService si Application Insights no está habilitado
            services.AddSingleton<ILoggerService, FileLoggerService>();
        }

        return services;
    }
}
