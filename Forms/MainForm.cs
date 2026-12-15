using LaVolpe.Buttons.Net;
using NszDesktop.Configuration;
using NszDesktop.Logging;
using NszDesktop.Localization;
using NszDesktop.Models;
using NszDesktop.Services;
using NszDesktop.Services.Interfaces;
using NszDesktop.Theme;

namespace NszDesktop.Forms;

public partial class MainForm : Form
{
    private readonly IConfigurationService _configuration = new ConfigurationService();
    private readonly ILogService _log = new LogService();
    private readonly IOperationService _operations;
    private AppSettings _settings = new();
    private OperationType _selectedOperation = OperationType.Compress;
    private CancellationTokenSource? _operationCancellation;
    private RunState _state = RunState.Ready;
    private bool _running;

    private enum RunState { Ready, Running, Completed, Cancelled, Error }

    public MainForm()
    {
        InitializeComponent();
        ThemeManager.Apply(this, _settings.DarkMode);
        ApplyTooltips();
        ShowState(RunState.Ready);
        _operations = new OperationService(new NszArgumentBuilder(), new ProcessRunner(), _log);
        _log.MessageWritten += OnLogMessage;
        Shown += async (_, _) => await LoadSettingsAsync();
    }

    private async void SelectFilesButton_Click(object sender, EventArgs e)
    {
        if (openFileDialog.ShowDialog(this) != DialogResult.OK) return;
        AddInputs(openFileDialog.FileNames);
        await SaveSettingsAsync();
    }

    private void MainForm_DragEnter(object? sender, DragEventArgs e)
    {
        var accepts = !_running && e.Data?.GetDataPresent(DataFormats.FileDrop) == true;
        e.Effect = accepts ? DragDropEffects.Copy : DragDropEffects.None;
        SetDropHighlight(accepts);
    }

    private void DropPanel_DragLeave(object? sender, EventArgs e) => SetDropHighlight(false);

    private void MainForm_DragDrop(object? sender, DragEventArgs e)
    {
        SetDropHighlight(false);
        if (!_running && e.Data?.GetData(DataFormats.FileDrop) is string[] paths) AddInputs(paths);
    }

    /// <summary>Resalta la zona de soltar mientras se arrastran archivos encima (colores de la paleta activa).</summary>
    private void SetDropHighlight(bool on) => ThemeManager.SetHighlight(dropPanel, on);

    private void AddInputs(IEnumerable<string> paths)
    {
        foreach (var path in paths.Where(IsSupportedInput))
            if (!inputListBox.Items.Contains(path)) inputListBox.Items.Add(path);
        statusLabel.Text = UiText.Format("Message.Queued", inputListBox.Items.Count);
    }

    private static bool IsSupportedInput(string path)
    {
        if (Directory.Exists(path)) return true;
        var extension = Path.GetExtension(path).ToLowerInvariant();
        return extension is ".nsp" or ".nspz" or ".nsz" or ".xci" or ".xcz" or ".ncz";
    }

    private void RemoveFileButton_Click(object sender, EventArgs e)
    {
        while (inputListBox.SelectedIndices.Count > 0) inputListBox.Items.RemoveAt(inputListBox.SelectedIndices[0]);
        statusLabel.Text = UiText.Format("Message.Queued", inputListBox.Items.Count);
    }

    private async void StartButton_Click(object sender, EventArgs e)
    {
        if (!TryCreateRequest(out var request)) return;
        SetRunning(true);
        using var cancellation = new CancellationTokenSource();
        _operationCancellation = cancellation;
        var completed = false;
        var cancelled = false;
        var failed = false;
        try { await _operations.ExecuteAsync(request, new Progress<OperationProgress>(UpdateProgress), cancellation.Token); }
        catch (OperationCanceledException) { cancelled = true; _log.Warning(UiText.Get("Message.Cancelled")); }
        catch (Exception exception) { failed = true; _log.Error(UiText.Get("Message.Failed"), exception); ShowError(exception.Message); }
        finally { completed = !cancelled && !failed; _operationCancellation = null; SetRunning(false); if (completed) SetCompleted(); else if (cancelled) SetCancelled(); else SetFailed(); await SaveSettingsAsync(); }
    }

    private void CancelButton_Click(object sender, EventArgs e) => _operationCancellation?.Cancel();

    private void CompressButton_Click(object sender, EventArgs e) => SelectOperation(OperationType.Compress);
    private void DecompressButton_Click(object sender, EventArgs e) => SelectOperation(OperationType.Decompress);
    private void VerifyButton_Click(object sender, EventArgs e) => SelectOperation(OperationType.Verify);
    private void InfoButton_Click(object sender, EventArgs e) => SelectOperation(OperationType.Info);
    private void TitleKeysButton_Click(object sender, EventArgs e) => SelectOperation(OperationType.TitleKeys);
    private void ExtractButton_Click(object sender, EventArgs e) => SelectOperation(OperationType.Extract);
    private void CreateButton_Click(object sender, EventArgs e) => SelectOperation(OperationType.Create);
    private void UndupeButton_Click(object sender, EventArgs e) => SelectOperation(OperationType.Undupe);

    private void SelectOperation(OperationType operation)
    {
        _selectedOperation = operation;
        var text = GetOperationText(operation);
        operationLabel.Text = text;
        statusLabel.Text = UiText.Format("Message.Selected", text);
        // LaVolpe agrupa los OptionButton del mismo contenedor: primero se desmarcan los demás y al final se marca el activo.
        var active = ButtonFor(operation);
        foreach (var button in new[] { compressButton, decompressButton, verifyButton, infoButton, titleKeysButton, extractButton, createButton, undupeButton })
            if (!ReferenceEquals(button, active)) button.Value = false;
        if (active is not null) active.Value = true;
    }

    private LaVolpeButton? ButtonFor(OperationType operation) => operation switch
    {
        OperationType.Compress => compressButton,
        OperationType.Decompress => decompressButton,
        OperationType.Verify => verifyButton,
        OperationType.Info => infoButton,
        OperationType.TitleKeys => titleKeysButton,
        OperationType.Extract => extractButton,
        OperationType.Create => createButton,
        OperationType.Undupe => undupeButton,
        _ => null
    };

    private static string GetOperationText(OperationType operation) => operation switch
    {
        OperationType.Compress => UiText.Get("Operation.Compress"), OperationType.Decompress => UiText.Get("Operation.Decompress"), OperationType.Verify => UiText.Get("Operation.Verify"), OperationType.Info => UiText.Get("Operation.Info"), OperationType.TitleKeys => UiText.Get("Operation.TitleKeys"), OperationType.Extract => UiText.Get("Operation.Extract"), OperationType.Create => UiText.Get("Operation.Create"), OperationType.Undupe => UiText.Get("Operation.Undupe"), _ => UiText.Get("Settings.Title")
    };

    private void OpenSettings_Click(object? sender, EventArgs e)
    {
        using var dialog = new SettingsForm(_configuration, _settings);
        if (dialog.ShowDialog(this) == DialogResult.OK) _settings = dialog.Settings;
        ApplyLanguage(); // también al cancelar: el diálogo previsualiza tema e idioma y hay que restaurarlos
    }

    private void Exit_Click(object? sender, EventArgs e) => Close();

    private bool TryCreateRequest(out OperationRequest request)
    {
        request = new(_selectedOperation, inputListBox.Items.Cast<string>().ToArray(), _settings.OutputDirectory ?? "",
            _settings.Executable, _settings.KeysPath, _settings.CompressionLevel, _settings.LongDistance,
            _settings.BlockMode, _settings.SolidMode, _settings.BlockSizePower, _settings.Threads,
            _settings.Verify, _settings.QuickVerify, _settings.Keep, _settings.FixPadding,
            _settings.Overwrite, _settings.RemoveSource, _settings.InfoDepth, _settings.ExtractRegex, _settings.Multi,
            _settings.ParseCnmt, _settings.RemoveOldVersion, _settings.UndupeDryRun, _settings.UndupeRename,
            _settings.UndupeHardlink, _settings.UndupeOldVersions, _settings.UndupePriorityList,
            _settings.UndupeWhitelist, _settings.UndupeBlacklist, _settings.MachineReadable, _settings.MinimalOutput);
        return true;
    }

    private void UpdateProgress(OperationProgress value)
    {
        if (value.Percentage is int percentage)
        {
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.Value = Math.Clamp(percentage, 0, 100);
        }
        else if (progressBar.Style != ProgressBarStyle.Marquee)
        {
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.MarqueeAnimationSpeed = 25;
        }
        statusLabel.Text = value.Message;
    }

    private void SetRunning(bool running)
    {
        _running = running;
        startButton.Enabled = !running;
        cancelButton.Enabled = running;
        selectFilesButton.Enabled = !running;
        removeFileButton.Enabled = !running;
        sidebarPanel.Enabled = !running;
        addFilesMenuItem.Enabled = !running;
        settingsMenuItem.Enabled = !running;
        if (running)
        {
            ShowState(RunState.Running);
            progressBar.Value = 0;
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.MarqueeAnimationSpeed = 25;
            statusLabel.Text = UiText.Get("Message.Processing");
        }
        else
        {
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.MarqueeAnimationSpeed = 0;
        }
    }

    private void SetCompleted()
    {
        progressBar.Style = ProgressBarStyle.Continuous;
        progressBar.Value = 100;
        statusLabel.Text = UiText.Get("Message.Completed");
        ShowState(RunState.Completed);
    }

    private void SetCancelled()
    {
        statusLabel.Text = UiText.Get("Message.Cancelled");
        ShowState(RunState.Cancelled);
    }

    private void SetFailed()
    {
        statusLabel.Text = UiText.Get("Message.Failed");
        ShowState(RunState.Error);
    }

    /// <summary>Muestra el estado en la píldora de la cabecera usando los colores semánticos de la paleta activa.</summary>
    private void ShowState(RunState state)
    {
        _state = state;
        var palette = ThemeManager.Current;
        var (text, color) = state switch
        {
            RunState.Running => (UiText.Get("Status.Running"), palette.Warning),
            RunState.Cancelled => (UiText.Get("Status.Cancelled"), palette.Warning),
            RunState.Error => (UiText.Get("Status.Error"), palette.Danger),
            RunState.Completed => (UiText.Get("Status.Completed"), palette.Success),
            _ => (UiText.Get("Status.Ready"), palette.Success)
        };
        headerStatusLabel.Text = text;
        ThemeManager.SetPill(statusPill, headerStatusLabel, color);
    }

    private void OnLogMessage(object? sender, string message)
    {
        if (logRichTextBox.IsDisposed) return;
        if (logRichTextBox.InvokeRequired) { logRichTextBox.BeginInvoke(() => OnLogMessage(sender, message)); return; }
        logRichTextBox.AppendText(message + Environment.NewLine);
        logRichTextBox.ScrollToCaret();
    }

    private async Task LoadSettingsAsync()
    {
        try { _settings = await _configuration.LoadAsync(); ApplyLanguage(); }
        catch (Exception exception) { _log.Error(UiText.Get("Message.SaveFailed"), exception); }
    }

    private async Task SaveSettingsAsync()
    {
        try { await _configuration.SaveAsync(_settings); }
        catch (Exception exception) { _log.Error(UiText.Get("Message.SaveFailed"), exception); }
    }

    private void ShowError(string message) => MessageBox.Show(this, message, "NSZ Desktop", MessageBoxButtons.OK, MessageBoxIcon.Error);

    private void ApplyLanguage()
    {
        ThemeManager.Apply(this, _settings.DarkMode);
        UiText.SetLanguage(_settings.Language);

        fileMenu.Text = UiText.Get("Menu.File");
        addFilesMenuItem.Text = UiText.Get("Queue.Add");
        exitMenuItem.Text = UiText.Get("Menu.Exit");
        toolsMenu.Text = UiText.Get("Menu.Tools");
        settingsMenuItem.Text = UiText.Get("Menu.Settings");
        settingsNavButton.Caption = UiText.Get("Menu.Settings");

        navCaptionLabel.Text = UiText.Get("Nav.Section");
        compressButton.Caption = UiText.Get("Nav.Compress");
        decompressButton.Caption = UiText.Get("Nav.Decompress");
        verifyButton.Caption = UiText.Get("Nav.Verify");
        infoButton.Caption = UiText.Get("Nav.Info");
        titleKeysButton.Caption = UiText.Get("Nav.TitleKeys");
        extractButton.Caption = UiText.Get("Nav.Extract");
        createButton.Caption = UiText.Get("Nav.Create");
        undupeButton.Caption = UiText.Get("Nav.Undupe");

        subtitleLabel.Text = UiText.Get("Header.Subtitle");
        dropTitleLabel.Text = UiText.Get("Drop.Title");
        dropHintLabel.Text = UiText.Get("Drop.Hint");
        queueTitleLabel.Text = UiText.Get("Queue.Title");
        selectFilesButton.Caption = UiText.Get("Queue.Add");
        removeFileButton.Caption = UiText.Get("Queue.Remove");
        runTitleLabel.Text = UiText.Get("Run.Title");
        startButton.Caption = UiText.Get("Button.Run");
        cancelButton.Caption = UiText.Get("Button.Cancel");
        logTitleLabel.Text = UiText.Get("Log.Title");

        ApplyTooltips();
        ShowState(_state);
        SelectOperation(_selectedOperation);
    }

    private void ApplyTooltips()
    {
        toolTip.SetToolTip(compressButton, UiText.Get("Tooltip.Compress"));
        toolTip.SetToolTip(decompressButton, UiText.Get("Tooltip.Decompress"));
        toolTip.SetToolTip(verifyButton, UiText.Get("Tooltip.Verify"));
        toolTip.SetToolTip(infoButton, UiText.Get("Tooltip.Info"));
        toolTip.SetToolTip(titleKeysButton, UiText.Get("Tooltip.TitleKeys"));
        toolTip.SetToolTip(extractButton, UiText.Get("Tooltip.Extract"));
        toolTip.SetToolTip(createButton, UiText.Get("Tooltip.Create"));
        toolTip.SetToolTip(undupeButton, UiText.Get("Tooltip.Undupe"));
        toolTip.SetToolTip(selectFilesButton, UiText.Get("Tooltip.Add"));
        toolTip.SetToolTip(removeFileButton, UiText.Get("Tooltip.Remove"));
        toolTip.SetToolTip(startButton, UiText.Get("Tooltip.Run"));
        toolTip.SetToolTip(cancelButton, UiText.Get("Tooltip.Cancel"));
    }
}
