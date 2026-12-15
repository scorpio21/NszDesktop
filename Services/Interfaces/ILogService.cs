namespace NszDesktop.Services.Interfaces;

public interface ILogService
{
    void Info(string message);
    void Warning(string message);
    void Error(string message, Exception? exception = null);
    event EventHandler<string>? MessageWritten;
}
