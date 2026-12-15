namespace NszDesktop.Models;

public sealed class AppSettings
{
    public string Language { get; set; } = "es";
    public bool DarkMode { get; set; } = true;
    public string Executable { get; set; } = "nsz";
    public string? KeysPath { get; set; } = Path.Combine(AppContext.BaseDirectory, ".switch");
    public string? OutputDirectory { get; set; }
    public int CompressionLevel { get; set; } = 18;
    public int BlockSizePower { get; set; } = 20;
    public int Threads { get; set; } = 0;
    public int Multi { get; set; } = 1;
    public int InfoDepth { get; set; } = 3;
    public string? ExtractRegex { get; set; }
    public bool LongDistance { get; set; }
    public bool BlockMode { get; set; }
    public bool SolidMode { get; set; } = true;
    public bool Verify { get; set; }
    public bool QuickVerify { get; set; }
    public bool Keep { get; set; }
    public bool FixPadding { get; set; }
    public bool Overwrite { get; set; }
    public bool RemoveSource { get; set; }
    public bool ParseCnmt { get; set; }
    public bool RemoveOldVersion { get; set; }
    public bool UndupeDryRun { get; set; }
    public bool UndupeRename { get; set; }
    public bool UndupeHardlink { get; set; }
    public bool UndupeOldVersions { get; set; }
    public string? UndupePriorityList { get; set; }
    public string? UndupeWhitelist { get; set; }
    public string? UndupeBlacklist { get; set; }
    public bool MachineReadable { get; set; }
    public bool MinimalOutput { get; set; }
}
