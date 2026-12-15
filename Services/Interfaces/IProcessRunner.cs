namespace NszDesktop.Services.Interfaces;

public interface IProcessRunner
{
    Task<int> RunAsync(string executable, IReadOnlyList<string> arguments,
        Action<string> onOutput, CancellationToken cancellationToken = default);
}
