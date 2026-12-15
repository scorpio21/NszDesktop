using System.Drawing.Drawing2D;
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
    private static readonly Font RowNameFont = new("Segoe UI", 10.5F);
    private static readonly Font RowDetailFont = new("Segoe UI", 8.25F);
    private static readonly Font RowGlyphFont = new("Segoe MDL2 Assets", 14F);

    private readonly IConfigurationService _configuration = new ConfigurationService();
    private readonly ILogService _log = new LogService();
    private readonly IOperationService _operations;
    private readonly Dictionary<string, long> _sizes = new(StringComparer.OrdinalIgnoreCase);
    private AppSettings _settings = new();
    private OperationType _selectedOperation = OperationType.Compress;
    private bool _syncingNav;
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
        commandBar.Resize += (_, _) => UpdateSettingsSummary();
        Shown += async (_, _) => await LoadSettingsAsync();
    }

    /// <summary>Atajos que antes daba la barra de menú: Ctrl+O añade archivos y Ctrl+, abre la configuración.</summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (!_running && keyData == (Keys.Control | Keys.O)) { SelectFilesButton_Click(this, EventArgs.Empty); return true; }
        if (!_running && keyData == (Keys.Control | Keys.Oemcomma)) { OpenSettings_Click(this, EventArgs.Empty); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private async void SelectFilesButton_Click(object? sender, EventArgs e)
    {
        if (_running || openFileDialog.ShowDialog(this) != DialogResult.OK) return;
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

    /// <summary>Resalta la zona de añadir archivos mientras se arrastran archivos encima.</summary>
    private void SetDropHighlight(bool on) => ThemeManager.SetHighlight(dropPanel, on);

    private void AddInputs(IEnumerable<string> paths)
    {
        foreach (var path in paths.Where(IsSupportedInput))
            if (!inputListBox.Items.Contains(path)) inputListBox.Items.Add(path);
        UpdateQueue();
        statusLabel.Text = UiText.Format("Message.Queued", inputListBox.Items.Count);
    }

    private static bool IsSupportedInput(string path)
    {
        if (Directory.Exists(path)) return true;
        var extension = Path.GetExtension(path).ToLowerInvariant();
        return extension is ".nsp" or ".nspz" or ".nsz" or ".xci" or ".xcz" or ".ncz";
    }

    private void RemoveFileButton_Click(object? sender, EventArgs e)
    {
        if (_running) return;
        while (inputListBox.SelectedIndices.Count > 0) inputListBox.Items.RemoveAt(inputListBox.SelectedIndices[0]);
        UpdateQueue();
        statusLabel.Text = inputListBox.Items.Count == 0 ? UiText.Get("Message.AddFiles") : UiText.Format("Message.Queued", inputListBox.Items.Count);
    }

    private void InputListBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete) { RemoveFileButton_Click(sender, e); e.Handled = true; }
    }

    private void InputListBox_Resize(object? sender, EventArgs e) => inputListBox.Invalidate();

    // ── Cola ─────────────────────────────────────────────────────────────────────────

    /// <summary>Actualiza el contador de la cola, el botón Quitar y el texto del botón principal.</summary>
    private void UpdateQueue()
    {
        var count = inputListBox.Items.Count;
        var total = inputListBox.Items.Cast<string>().Sum(SizeOf);
        queueCountLabel.Text = count == 0 ? UiText.Get("Queue.Empty") : UiText.Format("Queue.Count", count, FormatSize(total));
        removeFileButton.Visible = count > 0;
        var operation = UiText.Get(NavKey(_selectedOperation));
        startButton.Caption = count == 0 ? operation : UiText.Format("Button.RunCount", operation, count);
        startButton.Enabled = !_running && count > 0;
        inputListBox.Invalidate();
    }

    private long SizeOf(string path)
    {
        if (_sizes.TryGetValue(path, out var size)) return size;
        try { size = File.Exists(path) ? new FileInfo(path).Length : 0; } catch (IOException) { size = 0; } catch (UnauthorizedAccessException) { size = 0; }
        return _sizes[path] = size;
    }

    private static string FormatSize(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double value = bytes;
        var unit = 0;
        while (value >= 1024 && unit < units.Length - 1) { value /= 1024; unit++; }
        return unit == 0 ? $"{bytes} B" : $"{value:0.#} {units[unit]}";
    }

    /// <summary>Fila de la cola al estilo de una lista Fluent: icono, nombre, carpeta y tamaño.</summary>
    private void InputListBox_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= inputListBox.Items.Count) return;
        var p = ThemeManager.Current;
        var g = e.Graphics;
        var path = (string)inputListBox.Items[e.Index];
        var bounds = e.Bounds;
        var selected = (e.State & DrawItemState.Selected) != 0;
        var scale = DeviceDpi / 96f;
        int S(float v) => (int)Math.Round(v * scale);

        using (var back = new SolidBrush(inputListBox.BackColor)) g.FillRectangle(back, bounds);
        if (selected)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var row = Rectangle.Inflate(bounds, -S(4), -S(2));
            using var fill = new SolidBrush(ThemeManager.Blend(inputListBox.BackColor, p.Text, p.IsDark ? 0.08 : 0.05));
            using var shape = RoundRect(row, S(4));
            g.FillPath(fill, shape);
            using var pill = new SolidBrush(p.Primary);
            using var pillShape = RoundRect(new Rectangle(row.Left, row.Top + (row.Height - S(16)) / 2, S(3), S(16)), S(1));
            g.FillPath(pill, pillShape);
            g.SmoothingMode = SmoothingMode.Default;
        }
        else if (e.Index > 0)
        {
            using var line = new Pen(p.CardBorder);
            g.DrawLine(line, bounds.Left + S(16), bounds.Top, bounds.Right - S(16), bounds.Top);
        }

        var folder = Directory.Exists(path);
        var glyph = folder ? "" : "";
        var flags = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
        TextRenderer.DrawText(g, glyph, RowGlyphFont, new Rectangle(bounds.Left + S(16), bounds.Top, S(24), bounds.Height), p.Primary, flags | TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);

        var sizeText = folder ? UiText.Get("Queue.Folder") : FormatSize(SizeOf(path));
        var sizeWidth = S(96);
        var textLeft = bounds.Left + S(56);
        var textWidth = bounds.Right - S(16) - sizeWidth - textLeft;
        var name = folder ? new DirectoryInfo(path).Name : Path.GetFileName(path);
        var parent = Path.GetDirectoryName(path) ?? path;
        TextRenderer.DrawText(g, name, RowNameFont, new Rectangle(textLeft, bounds.Top + S(8), textWidth, S(22)), p.Text, flags | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(g, parent, RowDetailFont, new Rectangle(textLeft, bounds.Top + S(31), textWidth, S(18)), p.Muted, flags | TextFormatFlags.PathEllipsis);
        TextRenderer.DrawText(g, sizeText, RowDetailFont, new Rectangle(bounds.Right - S(16) - sizeWidth, bounds.Top, sizeWidth, bounds.Height), p.Muted, flags | TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
    }

    private static GraphicsPath RoundRect(Rectangle r, int radius)
    {
        var path = new GraphicsPath();
        var d = Math.Max(1, radius * 2);
        path.AddArc(r.Left, r.Top, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    // ── Ejecución ────────────────────────────────────────────────────────────────────

    private async void StartButton_Click(object? sender, EventArgs e)
    {
        if (_running || inputListBox.Items.Count == 0 || !TryCreateRequest(out var request)) return;
        SetRunning(true);
        using var cancellation = new CancellationTokenSource();
        _operationCancellation = cancellation;
        var cancelled = false;
        var failed = false;
        try { await _operations.ExecuteAsync(request, new Progress<OperationProgress>(UpdateProgress), cancellation.Token); }
        catch (OperationCanceledException) { cancelled = true; _log.Warning(UiText.Get("Message.Cancelled")); }
        catch (Exception exception) { failed = true; _log.Error(UiText.Get("Message.Failed"), exception); ShowError(exception.Message); }
        finally
        {
            _operationCancellation = null;
            SetRunning(false);
            if (cancelled) SetCancelled(); else if (failed) SetFailed(); else SetCompleted();
            await SaveSettingsAsync();
        }
    }

    private void CancelButton_Click(object? sender, EventArgs e) => _operationCancellation?.Cancel();

    private void CompressButton_SelectedChanged(object? sender, EventArgs e) => NavSelected(sender, OperationType.Compress);
    private void DecompressButton_SelectedChanged(object? sender, EventArgs e) => NavSelected(sender, OperationType.Decompress);
    private void VerifyButton_SelectedChanged(object? sender, EventArgs e) => NavSelected(sender, OperationType.Verify);
    private void InfoButton_SelectedChanged(object? sender, EventArgs e) => NavSelected(sender, OperationType.Info);
    private void TitleKeysButton_SelectedChanged(object? sender, EventArgs e) => NavSelected(sender, OperationType.TitleKeys);
    private void ExtractButton_SelectedChanged(object? sender, EventArgs e) => NavSelected(sender, OperationType.Extract);
    private void CreateButton_SelectedChanged(object? sender, EventArgs e) => NavSelected(sender, OperationType.Create);
    private void UndupeButton_SelectedChanged(object? sender, EventArgs e) => NavSelected(sender, OperationType.Undupe);

    /// <summary>
    /// LaVolpe marca la opción al recibir el foco (al pulsar el ratón o con el teclado) y entonces ya no lanza Click,
    /// así que la navegación responde a SelectedChanged. Se ignoran las desmarcas y los cambios hechos por código.
    /// </summary>
    private void NavSelected(object? sender, OperationType operation)
    {
        if (_syncingNav || sender is not LaVolpeButton { Value: true }) return;
        SelectOperation(operation);
    }

    private void SelectOperation(OperationType operation)
    {
        _selectedOperation = operation;
        operationLabel.Text = UiText.Get(NavKey(operation));
        subtitleLabel.Text = UiText.Get("Description." + operation);
        // LaVolpe agrupa los OptionButton del mismo contenedor: primero se desmarcan los demás y al final se marca el activo.
        var active = ButtonFor(operation);
        _syncingNav = true;
        try
        {
            foreach (var button in NavButtons)
                if (!ReferenceEquals(button, active)) button.Value = false;
            if (active is not null) active.Value = true;
        }
        finally { _syncingNav = false; }
        if (active is not null)
        {
            // Indicador Fluent: píldora de acento de 3 × 16 centrada en el borde izquierdo de la opción activa.
            navIndicator.Location = new Point(active.Left, active.Top + (active.Height - navIndicator.Height) / 2);
            navIndicator.BringToFront();
        }
        UpdateQueue();
    }

    private LaVolpeButton[] NavButtons => [compressButton, decompressButton, verifyButton, infoButton, titleKeysButton, extractButton, createButton, undupeButton];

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

    private static string NavKey(OperationType operation) => "Nav." + operation switch
    {
        OperationType.Compress => "Compress", OperationType.Decompress => "Decompress", OperationType.Verify => "Verify",
        OperationType.Info => "Info", OperationType.TitleKeys => "TitleKeys", OperationType.Extract => "Extract",
        OperationType.Create => "Create", _ => "Undupe"
    };

    private void OpenSettings_Click(object? sender, EventArgs e)
    {
        if (_running) return;
        using var dialog = new SettingsForm(_configuration, _settings);
        // La ventana principal se oculta mientras se configura: Configuración ocupa su lugar (centrada sobre ella
        // y con su propio botón en la barra de tareas) y al cerrarla vuelve la principal.
        dialog.StartPosition = FormStartPosition.Manual;
        dialog.Location = new Point(Left + (Width - dialog.Width) / 2, Top + (Height - dialog.Height) / 2);
        dialog.ShowInTaskbar = true;
        DialogResult result;
        Hide();
        try { result = dialog.ShowDialog(); }
        finally { Show(); Activate(); }
        if (result == DialogResult.OK) _settings = dialog.Settings;
        ApplyLanguage(); // también al cancelar: el diálogo previsualiza tema e idioma y hay que restaurarlos
    }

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
        startButton.Enabled = !running && inputListBox.Items.Count > 0;
        cancelButton.Visible = running;
        optionsButton.Visible = !running;
        changeSettingsButton.Enabled = !running;
        selectFilesButton.Enabled = !running;
        removeFileButton.Enabled = !running;
        dropPanel.Enabled = !running;
        sidebarPanel.Enabled = !running;
        progressBar.Visible = running;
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

    /// <summary>Muestra el estado en la etiqueta de la cabecera usando los colores semánticos de la paleta activa.</summary>
    private void ShowState(RunState state)
    {
        _state = state;
        var palette = ThemeManager.Current;
        var (text, color) = state switch
        {
            RunState.Running => (UiText.Get("Status.Running"), palette.Brand),
            RunState.Cancelled => (UiText.Get("Status.Cancelled"), palette.Warning),
            RunState.Error => (UiText.Get("Status.Error"), palette.Danger),
            RunState.Completed => (UiText.Get("Status.Completed"), palette.Success),
            _ => (UiText.Get("Status.Ready"), palette.Success)
        };
        headerStatusLabel.Text = text;
        ThemeManager.SetPill(statusPill, headerStatusLabel, color);
    }

    /// <summary>InfoBar de la cabecera: indica si se encuentra prod.keys en la carpeta configurada.</summary>
    private void UpdateKeysInfo()
    {
        var location = string.IsNullOrWhiteSpace(_settings.KeysPath) ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".switch") : _settings.KeysPath;
        var ready = File.Exists(location) || File.Exists(Path.Combine(location, "prod.keys")) || File.Exists(Path.Combine(location, "keys.txt"));
        infoTitleLabel.Text = UiText.Get(ready ? "Info.KeysReady.Title" : "Info.KeysMissing.Title");
        infoTextLabel.Text = UiText.Format(ready ? "Info.KeysReady.Text" : "Info.KeysMissing.Text", ShortPath(location));
        infoTextLabel.Left = infoTitleLabel.Right + LogicalToDeviceUnits(8);
        infoTextLabel.Width = infoBar.ClientSize.Width - infoTextLabel.Left - LogicalToDeviceUnits(16);
        ThemeManager.SetInfoBar(infoBar, infoGlyphLabel, ready ? ThemeManager.InfoSeverity.Success : ThemeManager.InfoSeverity.Warning);
        toolTip.SetToolTip(infoTextLabel, UiText.Format(ready ? "Info.KeysReady.Text" : "Info.KeysMissing.Text", location));
    }

    /// <summary>Acorta una ruta larga dejando la unidad y las dos últimas carpetas: «C:\…\Debug\.switch».</summary>
    private static string ShortPath(string path)
    {
        var parts = path.Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries);
        return parts.Length <= 4 ? path : string.Join(Path.DirectorySeparatorChar, parts[0], "…", parts[^2], parts[^1]);
    }

    /// <summary>Resumen de los ajustes que se usarán, a la izquierda de la barra de órdenes.</summary>
    private void UpdateSettingsSummary()
    {
        var parts = new List<string> { UiText.Format("Summary.Level", _settings.CompressionLevel) };
        if (_settings.SolidMode) parts.Add(UiText.Get("Summary.Solid"));
        else if (_settings.BlockMode) parts.Add(UiText.Get("Summary.Block"));
        if (_settings.Verify) parts.Add(UiText.Get(_settings.QuickVerify ? "Summary.VerifyQuick" : "Summary.VerifyFull"));
        parts.Add(string.IsNullOrWhiteSpace(_settings.OutputDirectory) ? UiText.Get("Summary.OutputSame") : UiText.Format("Summary.Output", _settings.OutputDirectory));
        settingsSummaryLabel.Text = string.Join(", ", parts);
        // «Cambiar» va justo detrás del resumen, que como mucho llega hasta los botones de la derecha.
        var max = optionsButton.Left - LogicalToDeviceUnits(96) - settingsSummaryLabel.Left;
        settingsSummaryLabel.Width = Math.Max(LogicalToDeviceUnits(80), Math.Min(max, TextRenderer.MeasureText(settingsSummaryLabel.Text, settingsSummaryLabel.Font).Width + LogicalToDeviceUnits(16)));
        changeSettingsButton.Left = settingsSummaryLabel.Right + LogicalToDeviceUnits(4);
        toolTip.SetToolTip(settingsSummaryLabel, settingsSummaryLabel.Text);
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
        try { _settings = await _configuration.LoadAsync(); }
        catch (Exception exception) { _log.Error(UiText.Get("Message.SaveFailed"), exception); }
        ApplyLanguage();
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

        settingsNavButton.Caption = UiText.Get("Menu.Settings");
        compressButton.Caption = UiText.Get("Nav.Compress");
        decompressButton.Caption = UiText.Get("Nav.Decompress");
        verifyButton.Caption = UiText.Get("Nav.Verify");
        infoButton.Caption = UiText.Get("Nav.Info");
        titleKeysButton.Caption = UiText.Get("Nav.TitleKeys");
        extractButton.Caption = UiText.Get("Nav.Extract");
        createButton.Caption = UiText.Get("Nav.Create");
        undupeButton.Caption = UiText.Get("Nav.Undupe");

        dropTitleLabel.Text = UiText.Get("Drop.Title");
        dropHintLabel.Text = UiText.Get("Drop.Hint");
        selectFilesButton.Caption = UiText.Get("Drop.Browse");
        queueTitleLabel.Text = UiText.Get("Queue.Title");
        queueCountLabel.Left = queueTitleLabel.Right + LogicalToDeviceUnits(10);
        removeFileButton.Caption = UiText.Get("Queue.Remove");
        logTitleLabel.Text = UiText.Get("Log.Title");
        optionsButton.Caption = UiText.Get("Command.Options");
        changeSettingsButton.Caption = UiText.Get("Command.Change");
        cancelButton.Caption = UiText.Get("Button.Cancel");
        if (!_running && _state == RunState.Ready && inputListBox.Items.Count == 0) statusLabel.Text = UiText.Get("Message.AddFiles");

        ApplyTooltips();
        ShowState(_state);
        UpdateKeysInfo();
        UpdateSettingsSummary();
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
