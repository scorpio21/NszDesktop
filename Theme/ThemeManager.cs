using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using LaVolpe.Buttons.Net;

namespace NszDesktop.Theme;

/// <summary>
/// Aplica en ejecución la paleta Windows 11 Fluent (clara u oscura). La estructura, tamaños, fuentes e iconos
/// se definen en el diseñador; aquí solo se colorea según el rol que el diseñador deja en <see cref="Control.Tag"/>:
/// <list type="bullet">
/// <item>Paneles: "lateral" (panel de navegación sobre Mica), "capa" (capa de contenido con la esquina superior izquierda
/// redondeada), "barra" (barra de órdenes inferior), "tarjeta" (tarjeta con borde), "zona" (añadir archivos, borde discontinuo),
/// "info" (InfoBar, color por código), "pill" (estado, color por código), "acento" (indicador de navegación), "linea".</item>
/// <item>Etiquetas: "ayuda" (texto secundario), "marca" (acento), "info" (texto de la InfoBar), "glifo" (icono de la InfoBar).</item>
/// <item>PictureBox: "icono" (se tiñe con el acento).</item>
/// <item>LaVolpeButton: "primario" (acento), "peligro", "nav" (navegación), "sutil" (sin fondo, texto de acento); sin Tag = estándar.</item>
/// </list>
/// </summary>
public static partial class ThemeManager
{
    private const int CardRadius = 8;
    private const int ControlRadius = 4;
    private static readonly HashSet<Control> Highlighted = new();
    private static readonly ConditionalWeakTable<object, Image> OriginalImages = new();

    public enum InfoSeverity { Success, Warning, Error }

    public static ThemePalette Current { get; private set; } = ThemePalette.Dark;

    public static void Apply(Form form, bool dark)
    {
        Current = SystemInformation.HighContrast ? ThemePalette.HighContrast : dark ? ThemePalette.Dark : ThemePalette.Light;
        form.SuspendLayout();
        form.BackColor = Current.Background;
        form.ForeColor = Current.Text;
        Visit(form, Current.Background);
        form.ResumeLayout(true);
        ApplyTitleBar(form, Current);
        StyleToolTips(form);
        form.Invalidate(true);
    }

    /// <summary>Resalta (o no) una zona de soltar mientras se arrastran archivos encima.</summary>
    public static void SetHighlight(Panel zone, bool on)
    {
        if (on) Highlighted.Add(zone); else Highlighted.Remove(zone);
        zone.BackColor = on ? Blend(Current.Card, Current.Primary, 0.12) : Current.Card;
        foreach (Control child in zone.Controls) if (child is not LaVolpeButton) child.BackColor = zone.BackColor;
        zone.Invalidate();
    }

    /// <summary>Colorea la etiqueta de estado: fondo suave del color semántico y texto en ese color.</summary>
    public static void SetPill(Panel pill, Label label, Color status)
    {
        pill.BackColor = Blend(Current.Layer, status, Current.IsDark ? 0.18 : 0.14);
        label.BackColor = pill.BackColor;
        label.ForeColor = Current.IsDark ? status : Blend(status, Color.Black, 0.25);
    }

    /// <summary>Colorea una InfoBar de Fluent (fondo, borde e icono) según su gravedad.</summary>
    public static void SetInfoBar(Panel bar, Label glyph, InfoSeverity severity)
    {
        var p = Current;
        var (back, icon) = severity switch
        {
            InfoSeverity.Success => (p.IsDark ? Color.FromArgb(57, 61, 27) : Color.FromArgb(223, 246, 221), p.Success),
            InfoSeverity.Warning => (p.IsDark ? Color.FromArgb(67, 53, 25) : Color.FromArgb(255, 244, 206), p.Warning),
            _ => (p.IsDark ? Color.FromArgb(68, 39, 38) : Color.FromArgb(253, 231, 233), p.Danger)
        };
        if (SystemInformation.HighContrast) (back, icon) = (SystemColors.Window, SystemColors.WindowText);
        bar.BackColor = back;
        foreach (Control child in bar.Controls) { child.BackColor = back; child.ForeColor = p.Text; }
        glyph.ForeColor = icon;
        glyph.Text = severity switch { InfoSeverity.Success => "", InfoSeverity.Warning => "", _ => "" };
        bar.Invalidate();
    }

    /// <summary>Mezcla dos colores: 0 devuelve <paramref name="from"/>, 1 devuelve <paramref name="to"/>.</summary>
    public static Color Blend(Color from, Color to, double amount)
    {
        amount = Math.Clamp(amount, 0, 1);
        return Color.FromArgb(
            (int)Math.Round(from.R + (to.R - from.R) * amount),
            (int)Math.Round(from.G + (to.G - from.G) * amount),
            (int)Math.Round(from.B + (to.B - from.B) * amount));
    }

    private static void Visit(Control parent, Color parentBack)
    {
        var p = Current;
        foreach (Control c in parent.Controls)
        {
            var role = c.Tag as string;
            var back = parentBack;
            switch (c)
            {
                case LaVolpeButton button:
                    ApplyButton(button, role, parentBack);
                    continue;

                case MenuStrip menu:
                    menu.BackColor = p.Background;
                    menu.ForeColor = p.Text;
                    continue;

                case Panel panel:
                    back = role switch
                    {
                        "lateral" or "barra" => p.Background,
                        "capa" => p.Layer,
                        "tarjeta" or "zona" or "pie" => p.Card,
                        "campo" => p.Input,
                        "linea" => p.Border,
                        "acento" => p.Primary,
                        "pill" or "info" => panel.BackColor,
                        _ => parentBack
                    };
                    panel.BackColor = back;
                    panel.ForeColor = p.Text;
                    if (role is "tarjeta" or "zona" or "info") Round(panel, CardRadius);
                    if (role is "pill" or "acento") Round(panel, ControlRadius);
                    if (role == "tarjeta") Hook(panel, PaintCard);
                    if (role == "zona") Hook(panel, PaintZone);
                    if (role == "info") Hook(panel, PaintCard);
                    if (role == "capa") { RoundTopLeft(panel); Hook(panel, PaintLayer); }
                    if (role == "barra") Hook(panel, PaintTopLine);
                    if (role == "campo") HookField(panel);
                    if (role == "zona" && Highlighted.Contains(panel)) back = panel.BackColor = Blend(p.Card, p.Primary, 0.12);
                    if (panel.AutoScroll) DarkScrollBars(panel, p.IsDark);
                    break;

                case TextBoxBase text:
                    text.BackColor = p.Input;
                    text.ForeColor = p.Text;
                    DarkScrollBars(text, p.IsDark);
                    break;

                case ListBox list:
                    list.BackColor = list.Parent?.Tag as string == "tarjeta" ? p.Card : p.Input;
                    list.ForeColor = p.Text;
                    DarkScrollBars(list, p.IsDark);
                    list.Invalidate();
                    break;

                case NumericUpDown numeric:
                    numeric.BackColor = p.Input;
                    numeric.ForeColor = p.Text;
                    if (numeric.Controls.Count > 0) DarkScrollBars(numeric.Controls[0], p.IsDark); // flechas arriba/abajo
                    continue; // sus controles internos no se recorren

                case ComboBox combo:
                    combo.BackColor = p.Input;
                    combo.ForeColor = p.Text;
                    combo.FlatStyle = p.IsDark ? FlatStyle.Standard : FlatStyle.Flat; // en oscuro el tema nativo DarkMode_CFD pinta el botón
                    DarkScrollBars(combo, p.IsDark, "DarkMode_CFD");
                    if (combo.DropDownStyle == ComboBoxStyle.DropDownList)
                    {
                        combo.DrawMode = SystemInformation.HighContrast ? DrawMode.Normal : DrawMode.OwnerDrawFixed;
                        combo.DrawItem -= DrawComboItem;
                        if (!SystemInformation.HighContrast) combo.DrawItem += DrawComboItem;
                    }
                    break;

                case CheckBox check:
                    check.BackColor = parentBack;
                    check.ForeColor = p.Text;
                    check.FlatAppearance.BorderColor = p.Border;
                    check.FlatAppearance.CheckedBackColor = parentBack;
                    check.FlatAppearance.MouseOverBackColor = parentBack;
                    break;

                case ProgressBar progress:
                    progress.BackColor = p.Border;
                    progress.ForeColor = p.Primary;
                    FlatProgress(progress);
                    break;

                case PictureBox picture:
                    picture.BackColor = parentBack;
                    if (role == "icono" && picture.Image is not null) picture.Image = Tint(Original(picture, picture.Image), p.Primary);
                    break;

                case Label label:
                    if (role is "pill" or "info" or "glifo") break; // los colorean SetPill y SetInfoBar
                    label.BackColor = parentBack;
                    label.ForeColor = role switch { "ayuda" => p.Muted, "marca" => p.Brand, _ => p.Text };
                    break;

                default:
                    c.BackColor = parentBack;
                    c.ForeColor = p.Text;
                    break;
            }

            Visit(c, back);
        }
    }

    private static void ApplyButton(LaVolpeButton button, string? role, Color parentBack)
    {
        var p = Current;
        var (normal, hover, pressed, text) = role switch
        {
            "primario" => (p.Primary, p.PrimaryHover, p.PrimaryPressed, p.PrimaryText),
            "peligro" => (p.Danger, Blend(p.Danger, p.Layer, 0.12), Blend(p.Danger, p.Layer, 0.24), p.PrimaryText),
            "nav" => (parentBack, p.Hover, p.Pressed, p.Text),
            "sutil" => (parentBack, p.Hover, p.Pressed, p.Brand),
            _ => (p.Control, p.ControlHover, p.Pressed, p.Text)
        };
        if (SystemInformation.HighContrast) (normal, hover, pressed, text) = (SystemColors.Control, SystemColors.Highlight, SystemColors.Highlight, SystemColors.ControlText);
        var accent = role is "primario" or "peligro";

        button.BeginDelayDrawing();
        button.BackColor = parentBack;
        button.BackColorButton = normal;
        button.ForeColor = text;
        button.HoverBackColor = hover;
        button.HoverForeColor = text;
        var palette = button.Palette;
        palette.NormalBackColor = normal;
        palette.HoverBackColor = hover;
        palette.PressedBackColor = pressed;
        palette.CheckedBackColor = p.Selected;
        palette.DisabledBackColor = accent ? p.Control : normal;
        palette.TextColor = text;
        palette.HoverTextColor = text;
        palette.DisabledTextColor = p.Muted;
        palette.FocusColor = p.Primary;
        // Los iconos del diseñador se tiñen con el color del texto del botón, como los glifos de Fluent.
        if (button.Picture is not null) button.Picture = Tint(Original(button, button.Picture), text);
        button.EndDelayDrawing();
        // LaVolpe (Flat/Hover) pinta un anillo 3D de 1 px en el borde exterior, después del evento Paint.
        // La región redondeada se recorta 1 px hacia dentro para que ese anillo no se vea.
        Round(button, ControlRadius, inset: 1);
        button.RedrawButton();
    }

    // ── Iconos ───────────────────────────────────────────────────────────────────────

    private static Image Original(object owner, Image current) => OriginalImages.GetValue(owner, _ => current);

    /// <summary>Copia de la imagen con todos sus píxeles del color indicado, conservando la transparencia.</summary>
    private static Image Tint(Image source, Color color)
    {
        var result = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(result);
        var matrix = new ColorMatrix(new[]
        {
            new float[] { 0, 0, 0, 0, 0 },
            new float[] { 0, 0, 0, 0, 0 },
            new float[] { 0, 0, 0, 0, 0 },
            new float[] { 0, 0, 0, 1, 0 },
            new float[] { color.R / 255f, color.G / 255f, color.B / 255f, 0, 1 }
        });
        using var attributes = new ImageAttributes();
        attributes.SetColorMatrix(matrix);
        g.DrawImage(source, new Rectangle(0, 0, source.Width, source.Height), 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
        return result;
    }

    // ── Formas y pintado ─────────────────────────────────────────────────────────────

    private static readonly ConditionalWeakTable<Control, int[]> RoundSpecs = new();

    private static void Round(Control control, int radius, int inset = 0)
    {
        RoundSpecs.AddOrUpdate(control, new[] { radius, inset });
        control.SizeChanged -= OnRoundedSizeChanged;
        control.SizeChanged += OnRoundedSizeChanged;
        // LaVolpe rehace su Region al crear el handle y al (des)habilitarse, después de lanzar el evento:
        // se vuelve a poner la nuestra en cuanto termina, o reaparece su borde 3D del canto.
        control.HandleCreated -= OnRoundedRegionReset;
        control.HandleCreated += OnRoundedRegionReset;
        control.EnabledChanged -= OnRoundedRegionReset;
        control.EnabledChanged += OnRoundedRegionReset;
        SetRoundRegion(control);
    }

    private static void OnRoundedRegionReset(object? sender, EventArgs e)
    {
        var control = (Control)sender!;
        if (control.IsHandleCreated && !control.IsDisposed) control.BeginInvoke(() => { if (!control.IsDisposed) SetRoundRegion(control); });
    }

    private static void OnRoundedSizeChanged(object? sender, EventArgs e) => SetRoundRegion((Control)sender!);

    private static int Scale(Control control, float value) => Math.Max(1, (int)Math.Round(value * control.DeviceDpi / 96.0));

    private static void SetRoundRegion(Control control)
    {
        if (!RoundSpecs.TryGetValue(control, out var spec)) return;
        var radius = Scale(control, spec[0]);
        var inset = spec[1];
        var bounds = new Rectangle(inset, inset, control.Width - inset * 2, control.Height - inset * 2);
        var old = control.Region;
        if (bounds.Width <= radius * 2 || bounds.Height <= radius * 2 || SystemInformation.HighContrast) control.Region = null;
        else
        {
            using var path = RoundedPath(bounds, radius);
            control.Region = new Region(path);
        }
        old?.Dispose();
    }

    /// <summary>Capa de contenido de Fluent: solo la esquina superior izquierda va redondeada.</summary>
    private static void RoundTopLeft(Control control)
    {
        void Set(object? s, EventArgs e)
        {
            var r = Scale(control, CardRadius) * 2;
            var old = control.Region;
            if (SystemInformation.HighContrast || control.Width <= r || control.Height <= r) { control.Region = null; old?.Dispose(); return; }
            using var path = new GraphicsPath();
            path.AddArc(0, 0, r, r, 180, 90);
            path.AddLine(r / 2, 0, control.Width, 0);
            path.AddLine(control.Width, 0, control.Width, control.Height);
            path.AddLine(control.Width, control.Height, 0, control.Height);
            path.CloseFigure();
            control.Region = new Region(path);
            old?.Dispose();
        }
        control.SizeChanged -= LayerSizeChanged;
        control.SizeChanged += LayerSizeChanged;
        Set(null, EventArgs.Empty);
        static void LayerSizeChanged(object? s, EventArgs e) => RoundTopLeft((Control)s!);
    }

    private static GraphicsPath RoundedPath(RectangleF r, float radius)
    {
        var d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.Left, r.Top, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static void Hook(Control control, PaintEventHandler handler)
    {
        control.Paint -= handler;
        control.Paint += handler;
        control.Invalidate();
    }

    private static void PaintCard(object? sender, PaintEventArgs e)
    {
        var card = (Control)sender!;
        var scale = card.DeviceDpi / 96f;
        var border = card.Tag as string == "info" ? Blend(card.BackColor, Current.Text, 0.08) : Current.CardBorder;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(border, scale);
        using var path = RoundedPath(new RectangleF(0.5f * scale, 0.5f * scale, card.Width - scale - 0.5f, card.Height - scale - 0.5f), (CardRadius - 0.5f) * scale);
        e.Graphics.DrawPath(pen, path);
    }

    private static void PaintZone(object? sender, PaintEventArgs e)
    {
        var zone = (Control)sender!;
        var on = Highlighted.Contains(zone);
        var scale = zone.DeviceDpi / 96f;
        using var pen = new Pen(on ? Current.Primary : Current.ZoneBorder, (on ? 2f : 1f) * scale) { DashStyle = on ? DashStyle.Solid : DashStyle.Dash };
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = RoundedPath(new RectangleF(1f * scale, 1f * scale, zone.Width - 2f * scale - 1, zone.Height - 2f * scale - 1), (CardRadius - 1) * scale);
        e.Graphics.DrawPath(pen, path);
    }

    private static void PaintLayer(object? sender, PaintEventArgs e)
    {
        var layer = (Control)sender!;
        var r = CardRadius * layer.DeviceDpi / 96f * 2;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(Current.LayerBorder);
        using var path = new GraphicsPath();
        path.AddLine(0.5f, layer.Height, 0.5f, r / 2);
        path.AddArc(0.5f, 0.5f, r, r, 180, 90);
        path.AddLine(r / 2, 0.5f, layer.Width, 0.5f);
        e.Graphics.DrawPath(pen, path);
    }

    private static void PaintTopLine(object? sender, PaintEventArgs e)
    {
        var bar = (Control)sender!;
        using var pen = new Pen(Current.LayerBorder);
        e.Graphics.DrawLine(pen, 0, 0, bar.Width, 0);
    }

    private static void HookField(Panel field)
    {
        Hook(field, PaintField);
        foreach (Control input in field.Controls)
        {
            input.Enter -= RepaintParent;
            input.Leave -= RepaintParent;
            input.Enter += RepaintParent;
            input.Leave += RepaintParent;
        }
    }

    private static void RepaintParent(object? sender, EventArgs e) => ((Control)sender!).Parent?.Invalidate();

    /// <summary>Campo de texto Fluent: borde fino y línea inferior que pasa al acento con el foco.</summary>
    private static void PaintField(object? sender, PaintEventArgs e)
    {
        var field = (Control)sender!;
        var focus = field.ContainsFocus;
        using var pen = new Pen(Current.Border);
        e.Graphics.DrawRectangle(pen, 0, 0, field.Width - 1, field.Height - 1);
        var thick = focus ? Scale(field, 2) : 1;
        using var bottom = new SolidBrush(focus ? Current.Primary : Current.FieldUnderline);
        e.Graphics.FillRectangle(bottom, 0, field.Height - thick, field.Width, thick);
    }

    private static void DrawComboItem(object? sender, DrawItemEventArgs e)
    {
        var combo = (ComboBox)sender!;
        var selected = (e.State & DrawItemState.Selected) != 0;
        using var brush = new SolidBrush(selected ? Current.Selected : combo.BackColor);
        e.Graphics.FillRectangle(brush, e.Bounds);
        var text = e.Index >= 0 && e.Index < combo.Items.Count ? combo.GetItemText(combo.Items[e.Index]) : combo.Text;
        TextRenderer.DrawText(e.Graphics, text, combo.Font, Rectangle.Inflate(e.Bounds, -4, 0), combo.ForeColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    // ── Controles nativos: barras de desplazamiento, barra de progreso y barra de título ──

    private static readonly ConditionalWeakTable<Control, string> NativeThemes = new();

    /// <summary>Tema visual nativo de Windows (barras de desplazamiento, flechas) acorde al modo; se reaplica si se recrea el handle.</summary>
    private static void DarkScrollBars(Control control, bool dark, string darkTheme = "DarkMode_Explorer")
    {
        NativeThemes.AddOrUpdate(control, dark ? darkTheme : "Explorer");
        control.HandleCreated -= OnNativeHandleCreated;
        control.HandleCreated += OnNativeHandleCreated;
        if (control.IsHandleCreated) ApplyNativeTheme(control);
    }

    private static void OnNativeHandleCreated(object? sender, EventArgs e) => ApplyNativeTheme((Control)sender!);

    private static void ApplyNativeTheme(Control control)
    {
        if (NativeThemes.TryGetValue(control, out var theme)) _ = SetWindowTheme(control.Handle, theme, null);
        control.Invalidate();
    }

    /// <summary>Barra de progreso plana con el acento (sin el verde del tema del sistema).</summary>
    private static void FlatProgress(ProgressBar progress)
    {
        void Set()
        {
            if (SystemInformation.HighContrast) return;
            _ = SetWindowTheme(progress.Handle, "", "");
            _ = SendMessage(progress.Handle, 0x0409, IntPtr.Zero, ToColorRef(progress.ForeColor)); // PBM_SETBARCOLOR
            _ = SendMessage(progress.Handle, 0x2001, IntPtr.Zero, ToColorRef(progress.BackColor)); // PBM_SETBKCOLOR
        }
        progress.HandleCreated -= OnProgressHandleCreated;
        progress.HandleCreated += OnProgressHandleCreated;
        if (progress.IsHandleCreated) Set();
        static void OnProgressHandleCreated(object? s, EventArgs e) => FlatProgress((ProgressBar)s!);
    }

    private static IntPtr ToColorRef(Color c) => (IntPtr)(c.R | (c.G << 8) | (c.B << 16));

    /// <summary>Barra de título oscura o clara, del mismo color que el fondo Mica (Windows 11).</summary>
    private static void ApplyTitleBar(Form form, ThemePalette p)
    {
        void Set()
        {
            var dark = p.IsDark ? 1 : 0;
            _ = DwmSetWindowAttribute(form.Handle, 20, ref dark, sizeof(int)); // DWMWA_USE_IMMERSIVE_DARK_MODE
            if (SystemInformation.HighContrast) return;
            var caption = (int)ToColorRef(p.Background);
            var text = (int)ToColorRef(p.Text);
            _ = DwmSetWindowAttribute(form.Handle, 35, ref caption, sizeof(int)); // DWMWA_CAPTION_COLOR
            _ = DwmSetWindowAttribute(form.Handle, 36, ref text, sizeof(int));    // DWMWA_TEXT_COLOR
        }
        if (form.IsHandleCreated) Set(); else form.HandleCreated += (_, _) => Set();
    }

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr hWnd, string? subAppName, string? subIdList);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}

/// <summary>Paleta Windows 11 Fluent (Mica, capa, tarjeta, acento) más colores semánticos de estado.</summary>
public sealed record ThemePalette(
    bool IsDark, Color Background, Color Layer, Color LayerBorder, Color Card, Color CardBorder, Color Input, Color Border,
    Color FieldUnderline, Color ZoneBorder, Color Text, Color Muted, Color Brand,
    Color Primary, Color PrimaryHover, Color PrimaryPressed, Color PrimaryText,
    Color Hover, Color Pressed, Color Selected, Color Control, Color ControlHover,
    Color Success, Color Warning, Color Danger)
{
    public static ThemePalette Dark { get; } = new(
        IsDark: true,
        Background: Color.FromArgb(32, 32, 32), Layer: Color.FromArgb(39, 39, 39), LayerBorder: Color.FromArgb(51, 51, 51),
        Card: Color.FromArgb(45, 45, 45), CardBorder: Color.FromArgb(56, 56, 56), Input: Color.FromArgb(45, 45, 45),
        Border: Color.FromArgb(60, 60, 60), FieldUnderline: Color.FromArgb(154, 154, 154), ZoneBorder: Color.FromArgb(90, 90, 90),
        Text: Color.White, Muted: Color.FromArgb(197, 197, 197), Brand: Color.FromArgb(96, 205, 255),
        Primary: Color.FromArgb(96, 205, 255), PrimaryHover: Color.FromArgb(90, 186, 230), PrimaryPressed: Color.FromArgb(81, 166, 205),
        PrimaryText: Color.Black,
        Hover: Color.FromArgb(45, 45, 45), Pressed: Color.FromArgb(41, 41, 41), Selected: Color.FromArgb(45, 45, 45),
        Control: Color.FromArgb(58, 58, 58), ControlHover: Color.FromArgb(69, 69, 69),
        Success: Color.FromArgb(108, 203, 95), Warning: Color.FromArgb(252, 225, 0), Danger: Color.FromArgb(255, 153, 164));

    public static ThemePalette Light { get; } = new(
        IsDark: false,
        Background: Color.FromArgb(243, 243, 243), Layer: Color.FromArgb(249, 249, 249), LayerBorder: Color.FromArgb(229, 229, 229),
        Card: Color.White, CardBorder: Color.FromArgb(229, 229, 229), Input: Color.White,
        Border: Color.FromArgb(229, 229, 229), FieldUnderline: Color.FromArgb(134, 134, 134), ZoneBorder: Color.FromArgb(160, 160, 160),
        Text: Color.FromArgb(26, 26, 26), Muted: Color.FromArgb(93, 93, 93), Brand: Color.FromArgb(0, 95, 184),
        Primary: Color.FromArgb(0, 95, 184), PrimaryHover: Color.FromArgb(25, 110, 191), PrimaryPressed: Color.FromArgb(49, 131, 202),
        PrimaryText: Color.White,
        Hover: Color.FromArgb(234, 234, 234), Pressed: Color.FromArgb(237, 237, 237), Selected: Color.FromArgb(234, 234, 234),
        Control: Color.FromArgb(232, 232, 232), ControlHover: Color.FromArgb(222, 222, 222),
        Success: Color.FromArgb(15, 123, 15), Warning: Color.FromArgb(157, 93, 0), Danger: Color.FromArgb(196, 43, 28));

    public static ThemePalette HighContrast { get; } = new(
        false, SystemColors.Window, SystemColors.Window, SystemColors.WindowText, SystemColors.Window, SystemColors.WindowText,
        SystemColors.Window, SystemColors.WindowText, SystemColors.WindowText, SystemColors.WindowText,
        SystemColors.WindowText, SystemColors.WindowText, SystemColors.Highlight,
        SystemColors.Highlight, SystemColors.Highlight, SystemColors.Highlight, SystemColors.HighlightText,
        SystemColors.Highlight, SystemColors.Highlight, SystemColors.Highlight, SystemColors.Control, SystemColors.Highlight,
        SystemColors.WindowText, SystemColors.WindowText, SystemColors.WindowText);
}
