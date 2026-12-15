using NszDesktop.Services.Interfaces;

namespace NszDesktop.Logging;

public sealed class LogService : ILogService
{
    public event EventHandler<string>? MessageWritten;

    public void Info(string message) => Write("INFO", message);

    public void Warning(string message) => Write("WARN", message);

    public void Error(string message, Exception? exception = null)
    {
        var detail = exception is null ? message : $"{message}: {exception.Message}";
        Write("ERROR", detail);
    }

    private void Write(string level, string message)
    {
        var line = $"[{DateTime.Now:HH:mm:ss}] {level}: {message}";
        MessageWritten?.Invoke(this, line);
    }
}
