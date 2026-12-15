using LaVolpe.Buttons.Net;
using NszDesktop.Configuration;
using NszDesktop.Localization;
using NszDesktop.Models;
using NszDesktop.Services.Interfaces;
using NszDesktop.Theme;

namespace NszDesktop.Forms;

public partial class SettingsForm : Form
{
    private readonly IConfigurationService _configuration;
    private readonly Dictionary<LaVolpeButton, Panel> _sections;
    private bool _navigating;
    private bool _syncingNav;
    public AppSettings Settings { get; private set; }

    public SettingsForm() : this(new ConfigurationService(), new AppSettings())
    {
    }

    public SettingsForm(IConfigurationService configuration, AppSettings settings)
    {
        InitializeComponent();
        _sections = new()
        {
            [navGeneralButton] = generalCard,
            [navAppearanceButton] = appearanceCard,
            [navPerformanceButton] = performanceCard,
            [navCompressionButton] = compressionCard,
            [navVerificationButton] = verificationCard,
            [navDeduplicationButton] = deduplicationCard,
            [navAdvancedButton] = advancedCard
        };
        contentScroll.Scroll += (_, _) => { if (!_navigating) UpdateActiveSection(); };
        contentScroll.MouseWheel += (_, _) => { if (!_navigating) UpdateActiveSection(); };
        _configuration = configuration;
        Settings = Copy(settings);
        LoadValues();
        ApplyLanguage();
        languageCombo.SelectedIndexChanged += LanguageCombo_SelectedIndexChanged;
        darkModeCheckBox.CheckedChanged += (_, _) => { Settings.DarkMode = darkModeCheckBox.Checked; ThemeManager.Apply(this, Settings.DarkMode); };
    }

    private void LoadValues()
    {
        executableTextBox.Text = Settings.Executable; keysTextBox.Text = Settings.KeysPath ?? ""; outputTextBox.Text = Settings.OutputDirectory ?? "";
        levelNumeric.Value = Settings.CompressionLevel; blockSizeNumeric.Value = Settings.BlockSizePower; threadsNumeric.Value = Settings.Threads; multiNumeric.Value = Settings.Multi; depthNumeric.Value = Settings.InfoDepth;
        blockCheckBox.Checked = Settings.BlockMode; solidCheckBox.Checked = Settings.SolidMode; longCheckBox.Checked = Settings.LongDistance; keepCheckBox.Checked = Settings.Keep; fixPaddingCheckBox.Checked = Settings.FixPadding; overwriteCheckBox.Checked = Settings.Overwrite; removeSourceCheckBox.Checked = Settings.RemoveSource;
        verifyCombo.SelectedIndex = Settings.Verify ? 2 : Settings.QuickVerify ? 1 : 0; extractRegexTextBox.Text = Settings.ExtractRegex ?? "";
        languageCombo.SelectedIndex = Settings.Language == "en" ? 1 : 0;
        darkModeCheckBox.Checked = Settings.DarkMode;
        parseCnmtCheckBox.Checked = Settings.ParseCnmt; removeOldVersionCheckBox.Checked = Settings.RemoveOldVersion; undupeDryRunCheckBox.Checked = Settings.UndupeDryRun; undupeRenameCheckBox.Checked = Settings.UndupeRename; undupeHardlinkCheckBox.Checked = Settings.UndupeHardlink; undupeOldVersionsCheckBox.Checked = Settings.UndupeOldVersions; machineReadableCheckBox.Checked = Settings.MachineReadable; minimalOutputCheckBox.Checked = Settings.MinimalOutput;
        priorityTextBox.Text = Settings.UndupePriorityList ?? ""; whitelistTextBox.Text = Settings.UndupeWhitelist ?? ""; blacklistTextBox.Text = Settings.UndupeBlacklist ?? "";
    }

    private async void SaveButton_Click(object? sender, EventArgs e)
    {
        Settings.Executable = executableTextBox.Text.Trim(); Settings.KeysPath = keysTextBox.Text.Trim(); Settings.OutputDirectory = outputTextBox.Text.Trim();
        Settings.Language = languageCombo.SelectedIndex == 1 ? "en" : "es";
        Settings.DarkMode = darkModeCheckBox.Checked;
        Settings.CompressionLevel = (int)levelNumeric.Value; Settings.BlockSizePower = (int)blockSizeNumeric.Value; Settings.Threads = (int)threadsNumeric.Value; Settings.Multi = (int)multiNumeric.Value; Settings.InfoDepth = (int)depthNumeric.Value;
        Settings.BlockMode = blockCheckBox.Checked; Settings.SolidMode = solidCheckBox.Checked; Settings.LongDistance = longCheckBox.Checked; Settings.Keep = keepCheckBox.Checked; Settings.FixPadding = fixPaddingCheckBox.Checked; Settings.Overwrite = overwriteCheckBox.Checked; Settings.RemoveSource = removeSourceCheckBox.Checked;
        Settings.Verify = verifyCombo.SelectedIndex == 2; Settings.QuickVerify = verifyCombo.SelectedIndex == 1; Settings.ExtractRegex = extractRegexTextBox.Text.Trim();
        Settings.ParseCnmt = parseCnmtCheckBox.Checked; Settings.RemoveOldVersion = removeOldVersionCheckBox.Checked; Settings.UndupeDryRun = undupeDryRunCheckBox.Checked; Settings.UndupeRename = undupeRenameCheckBox.Checked; Settings.UndupeHardlink = undupeHardlinkCheckBox.Checked; Settings.UndupeOldVersions = undupeOldVersionsCheckBox.Checked; Settings.MachineReadable = machineReadableCheckBox.Checked; Settings.MinimalOutput = minimalOutputCheckBox.Checked;
        Settings.UndupePriorityList = priorityTextBox.Text.Trim(); Settings.UndupeWhitelist = whitelistTextBox.Text.Trim(); Settings.UndupeBlacklist = blacklistTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(Settings.Executable)) { MessageBox.Show(this, UiText.Get("Message.ExecutableRequired"), UiText.Get("Settings.Title"), MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try { await _configuration.SaveAsync(Settings); DialogResult = DialogResult.OK; Close(); }
        catch (Exception exception) { MessageBox.Show(this, exception.Message, UiText.Get("Message.SaveFailed"), MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void BrowseKeysButton_Click(object? sender, EventArgs e) => BrowseFolder(keysTextBox);
    private void BrowseOutputButton_Click(object? sender, EventArgs e) => BrowseFolder(outputTextBox);

    private void BrowseFolder(TextBox target)
    {
        using var dialog = new FolderBrowserDialog();
        if (dialog.ShowDialog(this) == DialogResult.OK) target.Text = dialog.SelectedPath;
    }

    private void LanguageCombo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        Settings.Language = languageCombo.SelectedIndex == 1 ? "en" : "es";
        ApplyLanguage();
    }

    private void ApplyLanguage()
    {
        ThemeManager.Apply(this, Settings.DarkMode);
        UiText.SetLanguage(Settings.Language); Text = UiText.Get("Settings.Title"); settingsHeaderLabel.Text = UiText.Get("Settings.Title"); settingsIntroLabel.Text = UiText.Get("Settings.Intro"); languageLabel.Text = UiText.Get("Settings.Language"); executableLabel.Text = UiText.Get("Field.Executable"); keysLabel.Text = UiText.Get("Field.Keys"); outputLabel.Text = UiText.Get("Field.Output"); levelLabel.Text = UiText.Get("Field.Level"); blockSizeLabel.Text = UiText.Get("Field.BlockSize"); threadsLabel.Text = UiText.Get("Field.Threads"); multiLabel.Text = UiText.Get("Field.Multi"); depthLabel.Text = UiText.Get("Field.Depth"); verifyLabel.Text = UiText.Get("Field.Verify"); extractRegexLabel.Text = UiText.Get("Field.ExtractRegex"); priorityLabel.Text = UiText.Get("Field.Priority"); whitelistLabel.Text = UiText.Get("Field.Whitelist"); blacklistLabel.Text = UiText.Get("Field.Blacklist");
        generalTitleLabel.Text = navGeneralButton.Caption = UiText.Get("Settings.General");
        appearanceTitleLabel.Text = navAppearanceButton.Caption = UiText.Get("Settings.Appearance");
        performanceTitleLabel.Text = navPerformanceButton.Caption = UiText.Get("Settings.Performance");
        compressionTitleLabel.Text = navCompressionButton.Caption = UiText.Get("Settings.Compression");
        verificationTitleLabel.Text = navVerificationButton.Caption = UiText.Get("Settings.Verification");
        deduplicationTitleLabel.Text = navDeduplicationButton.Caption = UiText.Get("Settings.Deduplication");
        advancedTitleLabel.Text = navAdvancedButton.Caption = UiText.Get("Settings.Advanced");
        darkModeCheckBox.Text = UiText.Get("Settings.DarkMode"); saveButton.Caption = UiText.Get("Settings.Save"); cancelButton.Caption = UiText.Get("Settings.Close");
        blockCheckBox.Text = UiText.Get("Toggle.Block"); solidCheckBox.Text = UiText.Get("Toggle.Solid"); longCheckBox.Text = UiText.Get("Toggle.Long"); keepCheckBox.Text = UiText.Get("Toggle.Keep"); fixPaddingCheckBox.Text = UiText.Get("Toggle.FixPadding"); overwriteCheckBox.Text = UiText.Get("Toggle.Overwrite"); removeSourceCheckBox.Text = UiText.Get("Toggle.RemoveSource"); parseCnmtCheckBox.Text = UiText.Get("Toggle.ParseCnmt"); removeOldVersionCheckBox.Text = UiText.Get("Toggle.RemoveOld"); machineReadableCheckBox.Text = UiText.Get("Toggle.Machine"); minimalOutputCheckBox.Text = UiText.Get("Toggle.Minimal"); undupeDryRunCheckBox.Text = UiText.Get("Toggle.DryRun"); undupeRenameCheckBox.Text = UiText.Get("Toggle.Rename"); undupeHardlinkCheckBox.Text = UiText.Get("Toggle.Hardlink"); undupeOldVersionsCheckBox.Text = UiText.Get("Toggle.OldVersions");
        var languageIndex = languageCombo.SelectedIndex; languageCombo.Items.Clear(); languageCombo.Items.AddRange(new object[] { UiText.Get("Language.Spanish"), UiText.Get("Language.English") }); languageCombo.SelectedIndex = Math.Clamp(languageIndex, 0, 1);
        var verifyIndex = verifyCombo.SelectedIndex; verifyCombo.Items.Clear(); verifyCombo.Items.AddRange(new object[] { UiText.Get("Verify.None"), UiText.Get("Verify.Quick"), UiText.Get("Verify.Full") }); verifyCombo.SelectedIndex = Math.Clamp(verifyIndex, 0, 2);
        ApplyTooltips();
    }

    private void ApplyTooltips()
    {
        void Tip(Control control, string key, string? title = null) => ThemeManager.SetToolTip(toolTip, control, title, UiText.Get(key));
        Tip(navGeneralButton, "Tip.Nav.General"); Tip(navAppearanceButton, "Tip.Nav.Appearance"); Tip(navPerformanceButton, "Tip.Nav.Performance");
        Tip(navCompressionButton, "Tip.Nav.Compression"); Tip(navVerificationButton, "Tip.Nav.Verification");
        Tip(navDeduplicationButton, "Tip.Nav.Deduplication"); Tip(navAdvancedButton, "Tip.Nav.Advanced");
        Tip(executableTextBox, "Tip.Executable", executableLabel.Text); Tip(keysTextBox, "Tip.Keys", keysLabel.Text); Tip(outputTextBox, "Tip.Output", outputLabel.Text);
        Tip(keysBrowseButton, "Tip.KeysBrowse", keysLabel.Text); Tip(outputBrowseButton, "Tip.OutputBrowse", outputLabel.Text);
        Tip(languageCombo, "Tip.Language", languageLabel.Text); Tip(darkModeCheckBox, "Tip.DarkMode");
        Tip(levelNumeric, "Tip.Level", levelLabel.Text); Tip(blockSizeNumeric, "Tip.BlockSize", blockSizeLabel.Text); Tip(threadsNumeric, "Tip.Threads", threadsLabel.Text);
        Tip(multiNumeric, "Tip.Multi", multiLabel.Text); Tip(depthNumeric, "Tip.Depth", depthLabel.Text);
        Tip(blockCheckBox, "Tip.Block"); Tip(solidCheckBox, "Tip.Solid"); Tip(longCheckBox, "Tip.Long"); Tip(keepCheckBox, "Tip.Keep");
        Tip(fixPaddingCheckBox, "Tip.FixPadding"); Tip(overwriteCheckBox, "Tip.Overwrite"); Tip(removeSourceCheckBox, "Tip.RemoveSource");
        Tip(verifyCombo, "Tip.Verify", verifyLabel.Text);
        Tip(undupeDryRunCheckBox, "Tip.DryRun"); Tip(undupeRenameCheckBox, "Tip.Rename"); Tip(undupeHardlinkCheckBox, "Tip.Hardlink"); Tip(undupeOldVersionsCheckBox, "Tip.OldVersions");
        Tip(priorityTextBox, "Tip.Priority", priorityLabel.Text); Tip(whitelistTextBox, "Tip.Whitelist", whitelistLabel.Text); Tip(blacklistTextBox, "Tip.Blacklist", blacklistLabel.Text);
        Tip(extractRegexTextBox, "Tip.ExtractRegex", extractRegexLabel.Text); Tip(parseCnmtCheckBox, "Tip.ParseCnmt"); Tip(removeOldVersionCheckBox, "Tip.RemoveOld");
        Tip(machineReadableCheckBox, "Tip.Machine"); Tip(minimalOutputCheckBox, "Tip.Minimal");
        Tip(saveButton, "Tip.Save"); Tip(cancelButton, "Tip.Cancel");
    }

    /// <summary>Navegación lateral: desplaza el área de contenido hasta la tarjeta elegida.</summary>
    /// <remarks>
    /// LaVolpe marca la opción al recibir el foco (al pulsar o con el teclado) y entonces ya no lanza Click; por eso
    /// se usa SelectedChanged. Se ignoran las desmarcas y las marcas hechas por código al desplazar con la rueda.
    /// </remarks>
    private void SectionButton_SelectedChanged(object? sender, EventArgs e)
    {
        if (_syncingNav || sender is not LaVolpeButton { Value: true } button || !_sections.TryGetValue(button, out var card)) return;
        _navigating = true;
        try
        {
            // Distancia de la tarjeta a la primera: así la elegida queda arriba con el mismo margen que la primera.
            var target = card.Top - generalCard.Top;
            contentScroll.AutoScrollPosition = new Point(0, Math.Max(0, target));
        }
        finally { _navigating = false; }
        MarkActive(button);
    }

    /// <summary>Resalta en la navegación la sección que ocupa la parte superior de la vista.</summary>
    private void UpdateActiveSection()
    {
        var viewTop = LogicalToDeviceUnits(48);
        var active = _sections.First();
        foreach (var pair in _sections)
            if (pair.Value.Top <= viewTop) active = pair;
        var vertical = contentScroll.VerticalScroll;
        if (vertical.Visible && vertical.Value + vertical.LargeChange >= vertical.Maximum) active = _sections.Last();
        MarkActive(active.Key);
    }

    private void MarkActive(LaVolpeButton active)
    {
        // LaVolpe agrupa los OptionButton del mismo contenedor: primero se desmarcan los demás y al final se marca el activo.
        _syncingNav = true;
        try
        {
            foreach (var button in _sections.Keys) if (!ReferenceEquals(button, active)) button.Value = false;
            active.Value = true;
        }
        finally { _syncingNav = false; }
    }

    private static AppSettings Copy(AppSettings source) => new()
    {
        Language = source.Language, DarkMode = source.DarkMode, Executable = source.Executable, KeysPath = source.KeysPath, OutputDirectory = source.OutputDirectory, CompressionLevel = source.CompressionLevel,
        BlockSizePower = source.BlockSizePower, Threads = source.Threads, Multi = source.Multi, InfoDepth = source.InfoDepth, ExtractRegex = source.ExtractRegex,
        LongDistance = source.LongDistance, BlockMode = source.BlockMode, SolidMode = source.SolidMode, Verify = source.Verify, QuickVerify = source.QuickVerify,
        Keep = source.Keep, FixPadding = source.FixPadding, Overwrite = source.Overwrite, RemoveSource = source.RemoveSource
        ,ParseCnmt = source.ParseCnmt, RemoveOldVersion = source.RemoveOldVersion, UndupeDryRun = source.UndupeDryRun, UndupeRename = source.UndupeRename, UndupeHardlink = source.UndupeHardlink, UndupeOldVersions = source.UndupeOldVersions, UndupePriorityList = source.UndupePriorityList, UndupeWhitelist = source.UndupeWhitelist, UndupeBlacklist = source.UndupeBlacklist, MachineReadable = source.MachineReadable, MinimalOutput = source.MinimalOutput
    };
}
