using System.Text.Json;
using NszDesktop.Models;
using NszDesktop.Services.Interfaces;

namespace NszDesktop.Configuration;

public sealed class ConfigurationService : IConfigurationService
{
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "settings.json");

    public async Task<AppSettings> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_filePath)) return EnsureKeysFolder(CreateDefaultSettings());
        await using var stream = File.OpenRead(_filePath);
        var settings = await JsonSerializer.DeserializeAsync<AppSettings>(stream, cancellationToken: cancellationToken)
            ?? CreateDefaultSettings();
        if ((settings.Executable == "nsz" || settings.Executable.EndsWith("nsz-cli.exe", StringComparison.OrdinalIgnoreCase) || !File.Exists(settings.Executable)) && TryFindBundledExecutable() is string bundledExecutable)
            settings.Executable = bundledExecutable;
        settings.KeysPath ??= DefaultKeysFolder;
        return EnsureKeysFolder(settings);
    }

    private static string DefaultKeysFolder => Path.Combine(AppContext.BaseDirectory, ".switch");

    /// <summary>Crea la carpeta de claves por defecto (junto al ejecutable) para que el usuario sepa dónde poner prod.keys.</summary>
    private static AppSettings EnsureKeysFolder(AppSettings settings)
    {
        var path = settings.KeysPath;
        if (string.IsNullOrWhiteSpace(path) || File.Exists(path) || Directory.Exists(path)) return settings;
        if (!string.Equals(Path.GetFullPath(path), Path.GetFullPath(DefaultKeysFolder), StringComparison.OrdinalIgnoreCase)) return settings;
        try { Directory.CreateDirectory(path); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        return settings;
    }

    private static AppSettings CreateDefaultSettings() => new() { Executable = TryFindBundledExecutable() ?? "nsz" };

    private static string? TryFindBundledExecutable()
    {
        var bundledPath = Path.Combine(AppContext.BaseDirectory, "Tools", "nsz-cli", "nsz.exe");
        return File.Exists(bundledPath) ? bundledPath : null;
    }

    public async Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(_filePath)!;
        Directory.CreateDirectory(directory);
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, settings,
            new JsonSerializerOptions { WriteIndented = true }, cancellationToken);
    }
}
