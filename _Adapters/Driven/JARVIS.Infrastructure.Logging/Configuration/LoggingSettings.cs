
namespace JARVIS.Infrastructure.Logging.Configuration;

public class LoggingSettings
{
    // Nivel mínimo de log (Debug, Information, Warning, Error, Critical)
    public string MinimumLogLevel { get; set; } = "Information";

    // Configuración específica para logs de archivo
    public FileLoggingSettings FileLogging { get; set; } = null!;

    // Configuración específica para Application Insights
    public AppInsightsSettings ApplicationInsights { get; set; } = null!;
}

public class FileLoggingSettings
{
    public string FilePath { get; set; } = "Logs/SIAT-log.txt"; // Ruta por defecto
    public bool EnableFileLogging { get; set; } = true;          // Habilitar o no
    public long MaxFileSizeInMB { get; set; } = 10;              // Tamaño máximo del archivo
}

public class AppInsightsSettings
{
    public string InstrumentationKey { get; set; } = null!;
    public bool EnableTelemetry { get; set; } = true;
}

