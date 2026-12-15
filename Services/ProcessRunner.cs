using System.Diagnostics;
using NszDesktop.Localization;
using NszDesktop.Services.Interfaces;

namespace NszDesktop.Services;

public sealed class ProcessRunner : IProcessRunner
{
    public async Task<int> RunAsync(string executable, IReadOnlyList<string> arguments,
        Action<string> onOutput, CancellationToken cancellationToken = default)
    {
        using var process = new Process { StartInfo = CreateStartInfo(executable, arguments) };
        process.OutputDataReceived += (_, e) => { if (e.Data is not null) onOutput(e.Data); };
        process.ErrorDataReceived += (_, e) => { if (e.Data is not null) onOutput(e.Data); };
        try
        {
            if (!process.Start()) throw new InvalidOperationException(UiText.Get("Message.ProcessStartFailed"));
        }
        catch (System.ComponentModel.Win32Exception exception)
        {
            throw new FileNotFoundException(UiText.Format("Message.ExecutableMissing", executable), executable, exception);
        }
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        await WaitForExitAsync(process, cancellationToken);
        return process.ExitCode;
    }

    private static ProcessStartInfo CreateStartInfo(string executable, IReadOnlyList<string> arguments)
    {
        var info = new ProcessStartInfo { FileName = executable, UseShellExecute = false,
            RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true };
        foreach (var argument in arguments) info.ArgumentList.Add(argument);
        return info;
    }

    private static async Task WaitForExitAsync(Process process, CancellationToken token)
    {
        try { await process.WaitForExitAsync(token); }
        catch (OperationCanceledException) { TryKill(process); throw; }
    }

    private static void TryKill(Process process)
    {
        try { if (!process.HasExited) process.Kill(entireProcessTree: true); }
        catch (InvalidOperationException) { }
    }
}
