using NszDesktop.Models;
using NszDesktop.Services.Interfaces;

namespace NszDesktop.Services;

public sealed class NszArgumentBuilder : IArgumentBuilder
{
    public IReadOnlyList<string> Build(OperationRequest request, string input)
    {
        var args = new List<string>();
        AddOperation(args, request);
        AddCommonOptions(args, request);
        AddToolOptions(args, request);
        AddCompressionOptions(args, request);
        AddUndupeOptions(args, request);
        args.Add(input);
        return args;
    }

    private static void AddOperation(List<string> args, OperationRequest request)
    {
        if (request.Type == OperationType.Create)
        {
            args.Add("--create");
            args.Add(string.IsNullOrWhiteSpace(request.OutputDirectory) ? "output.nsp" : request.OutputDirectory);
            return;
        }
        args.Add(request.Type switch
        {
            OperationType.Compress => "-C", OperationType.Decompress => "-D", OperationType.Verify => "--verify",
            OperationType.Info => "--info", OperationType.TitleKeys => "--titlekeys", OperationType.Extract => "--extract",
            OperationType.Undupe => "--undupe", _ => throw new ArgumentOutOfRangeException(nameof(request.Type))
        });
    }

    private static void AddCommonOptions(List<string> args, OperationRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.KeysPath)) args.AddRange(["--keys", request.KeysPath]);
        if (request.Type is OperationType.Compress or OperationType.Decompress && !string.IsNullOrWhiteSpace(request.OutputDirectory)) args.AddRange(["--output", request.OutputDirectory]);
        if (request.Overwrite) args.Add("--overwrite");
        if (request.RemoveSource) args.Add("--rm-source");
        if (request.Type is OperationType.Compress or OperationType.Decompress && request.Verify) args.Add("--verify");
        if (request.Type is OperationType.Compress or OperationType.Decompress && request.QuickVerify) args.Add("--quick-verify");
        if (request.MachineReadable) args.Add("--machine-readable");
        if (request.MinimalOutput) args.Add("--minimal-output");
    }

    private static void AddToolOptions(List<string> args, OperationRequest request)
    {
        if (request.Type is OperationType.Info or OperationType.Extract) args.AddRange(["--depth", request.InfoDepth.ToString()]);
        if (request.Type == OperationType.Extract && !string.IsNullOrWhiteSpace(request.ExtractRegex)) args.AddRange(["--extractregex", request.ExtractRegex]);
    }

    private static void AddCompressionOptions(List<string> args, OperationRequest request)
    {
        if (request.Type != OperationType.Compress) return;
        args.AddRange(["--level", request.CompressionLevel.ToString()]);
        if (request.LongDistance) args.Add("--long");
        if (request.BlockMode) args.Add("--block");
        if (request.SolidMode) args.Add("--solid");
        if (request.BlockMode) args.AddRange(["--bs", request.BlockSizePower.ToString()]);
        if (request.Threads > 0) args.AddRange(["--threads", request.Threads.ToString()]);
        if (request.Multi > 1) args.AddRange(["--multi", request.Multi.ToString()]);
        if (request.Keep) args.Add("--keep");
        if (request.FixPadding) args.Add("--fix-padding");
        if (request.ParseCnmt) args.Add("--alwaysParseCnmt");
        if (request.RemoveOldVersion) args.Add("--rm-old-version");
    }

    private static void AddUndupeOptions(List<string> args, OperationRequest request)
    {
        if (request.Type != OperationType.Undupe) return;
        if (request.UndupeDryRun) args.Add("--undupe-dryrun");
        if (request.UndupeRename) args.Add("--undupe-rename");
        if (request.UndupeHardlink) args.Add("--undupe-hardlink");
        if (request.UndupeOldVersions) args.Add("--undupe-old-versions");
        AddPattern(args, "--undupe-prioritylist", request.UndupePriorityList);
        AddPattern(args, "--undupe-whitelist", request.UndupeWhitelist);
        AddPattern(args, "--undupe-blacklist", request.UndupeBlacklist);
    }

    private static void AddPattern(List<string> args, string name, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value)) args.AddRange([name, value]);
    }
}
