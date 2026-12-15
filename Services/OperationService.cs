using System.Text.RegularExpressions;
using NszDesktop.Localization;
using NszDesktop.Models;
using NszDesktop.Services.Interfaces;

namespace NszDesktop.Services;

public sealed class OperationService : IOperationService
{
    private static readonly Regex ProgressPattern = new(@"(?<value>\d{1,3})%", RegexOptions.Compiled);
    private readonly IArgumentBuilder _argumentBuilder;
    private readonly IProcessRunner _processRunner;
    private readonly ILogService _log;

    public OperationService(IArgumentBuilder argumentBuilder, IProcessRunner processRunner, ILogService log)
    {
        _argumentBuilder = argumentBuilder;
        _processRunner = processRunner;
        _log = log;
    }

    public async Task ExecuteAsync(OperationRequest request, IProgress<OperationProgress> progress,
        CancellationToken cancellationToken = default)
    {
        Validate(request);
        for (var index = 0; index < request.Inputs.Count; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var input = request.Inputs[index];
            progress.Report(new(UiText.Format("Message.ProcessingFile", Path.GetFileName(input), index + 1, request.Inputs.Count), 0));
            var exitCode = await RunSingleAsync(request, input, progress, cancellationToken);
            if (exitCode != 0) throw new InvalidOperationException(UiText.Format("Message.ExitCode", exitCode));
        }
        progress.Report(new(UiText.Get("Message.Completed"), 100));
    }

    private async Task<int> RunSingleAsync(OperationRequest request, string input,
        IProgress<OperationProgress> progress, CancellationToken token)
    {
        var args = _argumentBuilder.Build(request, input);
        _log.Info(UiText.Format("Log.Executing", Path.GetFileName(input)));
        return await _processRunner.RunAsync(request.Executable, args, line => ReportLine(line, progress), token);
    }

    private void ReportLine(string line, IProgress<OperationProgress> progress)
    {
        _log.Info(line);
        var match = ProgressPattern.Match(line);
        int? value = match.Success && int.TryParse(match.Groups["value"].Value, out var parsed) ? parsed : null;
        progress.Report(new(line, value));
    }

    private static void Validate(OperationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Executable)) throw new ArgumentException("Indica el ejecutable de NSZ.");
        if (request.Inputs.Count == 0) throw new ArgumentException(UiText.Get("Message.NoInputs"));
        if (request.Inputs.Any(path => !File.Exists(path) && !Directory.Exists(path))) throw new FileNotFoundException(UiText.Get("Message.InputMissing"));
        if (!string.IsNullOrWhiteSpace(request.OutputDirectory) && !Directory.Exists(request.OutputDirectory))
            Directory.CreateDirectory(request.OutputDirectory);
        if (request.Verify && request.QuickVerify) throw new ArgumentException(UiText.Get("Message.VerifyConflict"));
    }
}
