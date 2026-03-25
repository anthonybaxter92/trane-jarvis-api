using Microsoft.Extensions.Options;
using JARVIS.Infrastructure.Logging.Configuration;
using JARVIS.Infrastructure.Logging.Contracts;

namespace JARVIS.Infrastructure.Logging.Implementations;

public class FileLoggerService : ILoggerService
{
    private readonly string _filePath;
    private readonly bool _enableFileLogging;

    public FileLoggerService(IOptions<LoggingSettings> loggingSettings)
    {
        var fileLoggingSettings = loggingSettings.Value.FileLogging;
        _filePath = fileLoggingSettings.FilePath;
        _enableFileLogging = fileLoggingSettings.EnableFileLogging;

        // Asegurarse de que el directorio del archivo exista
        if (_enableFileLogging && !string.IsNullOrWhiteSpace(_filePath))
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory!);
            }
        }
    }

    public void LogInformation(string message)
    {
        LogToFile($"[INFO] {DateTime.Now}: {message}");
    }

    public void LogWarning(string message)
    {
        LogToFile($"[WARN] {DateTime.Now}: {message}");
    }

    public void LogError(string message, Exception ex = null!)
    {
        var errorMessage = $"[ERROR] {DateTime.Now}: {message}";
        if (ex != null)
        {
            errorMessage += $"\nException: {ex.Message}\nStackTrace: {ex.StackTrace}";
        }
        LogToFile(errorMessage);
    }

    private void LogToFile(string message)
    {
        if (!_enableFileLogging)
            return;

        try
        {
            File.AppendAllText(_filePath, message + Environment.NewLine);
        }
        catch (Exception ex)
        {
            // Si ocurre un error al escribir en el archivo, podrías manejarlo aquí
            Console.WriteLine($"Error writing to log file: {ex.Message}");
        }
    }
}
