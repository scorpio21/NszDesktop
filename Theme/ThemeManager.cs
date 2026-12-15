using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using LaVolpe.Buttons.Net;
using NszDesktop.Controls;

namespace NszDesktop.Theme;

/// <summary>
/// Aplica la paleta clara/oscura en ejecución (estilo AOUpdate). La estructura, tamaños, fuentes e iconos
/// se definen en el diseñador; aquí solo se colorea según el rol que el diseñador deja en <see cref="Control.Tag"/>:
/// <list type="bullet">
/// <item>Paneles: "lateral", "tarjeta" (redondeada), "pie" (barra inferior), "zona" (soltar archivos, borde discontinuo),
/// "campo" (marco de un TextBox sin borde), "pill" (etiqueta de estado, color por código), "linea" (separador).</item>
/// <item>Etiquetas: "ayuda" (texto secundario), "marca" (acento).</item>
/// <item>LaVolpeButton: "primario", "peligro", "nav" (navegación lateral); sin Tag = secundario.</item>
/// </list>
/// </summary>
public static class ThemeManager
{
    private const int Radius = 8;
    private static readonly HashSet<Control> Highlighted = new();

    public static ThemePalette Current { get; private set; } = ThemePalette.Dark;

    public static void Apply(Form form, bool dark)
    {
        Current = SystemInformation.HighContrast ? ThemePalette.HighContrast : dark ? ThemePalette.Dark : ThemePalette.Light;
        form.SuspendLayout();
        form.BackColor = Current.Background;
        form.ForeColor = Current.Text;
        Visit(form, Current.Background);
        form.ResumeLayout(true);
        ApplyTitleBar(form, Current.IsDark);
        form.Invalidate(true);
    }

    /// <summary>Resalta (o no) una zona de soltar mientras se arrastran archivos encima.</summary>
    public static void SetHighlight(Panel zone, bool on)
    {
        if (on) Highlighted.Add(zone); else Highlighted.Remove(zone);
        zone.BackColor = on ? Blend(Current.Card, Current.Primary, 0.12) : Current.Card;
        foreach (Control child in zone.Controls) child.BackColor = zone.BackColor;
        zone.Invalidate();
    }

    /// <summary>Colorea la píldora de estado: fondo suave del color semántico y texto en ese color.</summary>
    public static void SetPill(Panel pill, Label label, Color status)
    {
        pill.BackColor = Blend(Current.Background, status, Current.IsDark ? 0.2 : 0.14);
        label.BackColor = pill.BackColor;
        label.ForeColor = status;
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
                    menu.Renderer = p.IsDark ? new DarkMenuRenderer() : new ToolStripProfessionalRenderer();
                    foreach (ToolStripItem item in menu.Items) ApplyMenuItem(item, p);
                    continue;

                case SplitContainer split:
                    split.BackColor = p.Background;
                    back = p.Background;
                    break;

                case Panel panel: // también los paneles internos del SplitContainer
                    back = role switch
                    {
                        "lateral" => p.Sidebar,
                        "tarjeta" or "zona" or "pie" => p.Card,
                        "campo" => p.Input,
                        "linea" => p.Border,
                        "pill" => panel.BackColor,
                        _ => parentBack
                    };
                    panel.BackColor = back;
                    panel.ForeColor = p.Text;
                    if (role is "tarjeta" or "zona" or "pill") Round(panel);
                    if (role == "zona") Hook(panel, PaintZone);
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
                    list.BackColor = p.Input;
                    list.ForeColor = p.Text;
                    DarkScrollBars(list, p.IsDark);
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
                    DarkScrollBars(combo, p.IsDark, "DarkMode_CFD"); // botón desplegable y lista oscuros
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

                case Label label:
                    if (role == "pill") break; // lo colorea SetPill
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
            "primario" => (p.Primary, p.PrimaryHover, p.PrimaryPressed, Color.White),
            "peligro" => (p.Danger, Blend(p.Danger, Color.White, 0.12), Blend(p.Danger, Color.Black, 0.15), Color.White),
            "nav" => (parentBack, p.Hover, p.Pressed, p.Text),
            _ => (p.Control, p.ControlHover, p.Pressed, p.Text)
        };
        if (SystemInformation.HighContrast) (normal, hover, pressed, text) = (SystemColors.Control, SystemColors.Highlight, SystemColors.Highlight, SystemColors.ControlText);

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
        palette.DisabledBackColor = role is "primario" or "peligro" ? Blend(normal, parentBack, 0.55) : normal;
        palette.TextColor = text;
        palette.HoverTextColor = text;
        palette.DisabledTextColor = role is "primario" or "peligro" ? Blend(text, parentBack, 0.35) : p.Muted;
        palette.FocusColor = p.Primary;
        button.EndDelayDrawing();
        // LaVolpe (Flat/Hover) pinta siempre un anillo 3D blanco/gris de 1 px en el borde exterior, después del evento Paint.
        // La región redondeada se recorta 1 px hacia dentro para que ese anillo no se vea.
        Round(button, inset: 1);
        button.RedrawButton();
    }

    private static void ApplyMenuItem(ToolStripItem item, ThemePalette p)
    {
        item.ForeColor = p.Text;
        if (item is ToolStripMenuItem menuItem)
        {
            menuItem.DropDown.BackColor = p.IsDark ? p.Card : SystemColors.Menu;
            foreach (ToolStripItem child in menuItem.DropDownItems) ApplyMenuItem(child, p);
        }
    }

    // ── Formas y pintado ─────────────────────────────────────────────────────────────

    private static void Round(Control control, int inset = 0)
    {
        control.SizeChanged -= OnRoundedSizeChanged;
        control.SizeChanged -= OnRoundedInsetSizeChanged;
        control.SizeChanged += inset == 0 ? OnRoundedSizeChanged : OnRoundedInsetSizeChanged;
        SetRoundRegion(control, inset);
    }

    private static void OnRoundedSizeChanged(object? sender, EventArgs e) => SetRoundRegion((Control)sender!, 0);
    private static void OnRoundedInsetSizeChanged(object? sender, EventArgs e) => SetRoundRegion((Control)sender!, 1);

    private static void SetRoundRegion(Control control, int inset)
    {
        var radius = Math.Max(1, (int)Math.Round(Radius * control.DeviceDpi / 96.0));
        var bounds = new Rectangle(inset, inset, control.Width - inset * 2, control.Height - inset * 2);
        var old = control.Region;
        if (bounds.Width <= radius * 2 || bounds.Height <= radius * 2) control.Region = null;
        else if (SystemInformation.HighContrast) control.Region = new Region(bounds);
        else
        {
            using var path = RoundedPath(bounds, radius);
            control.Region = new Region(path);
        }
        old?.Dispose();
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

    private static void PaintZone(object? sender, PaintEventArgs e)
    {
        var zone = (Control)sender!;
        var on = Highlighted.Contains(zone);
        var scale = zone.DeviceDpi / 96f;
        using var pen = new Pen(on ? Current.Primary : Current.Border, (on ? 2f : 1.5f) * scale) { DashStyle = on ? DashStyle.Solid : DashStyle.Dash };
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = RoundedPath(new RectangleF(1.5f * scale, 1.5f * scale, zone.Width - 3f * scale - 1, zone.Height - 3f * scale - 1), (Radius - 1) * scale);
        e.Graphics.DrawPath(pen, path);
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

    private static void PaintField(object? sender, PaintEventArgs e)
    {
        var field = (Control)sender!;
        using var pen = new Pen(field.ContainsFocus ? Current.Primary : Current.Border);
        e.Graphics.DrawRectangle(pen, 0, 0, field.Width - 1, field.Height - 1);
    }

    private static void DrawComboItem(object? sender, DrawItemEventArgs e)
    {
        var combo = (ComboBox)sender!;
        var selected = (e.State & DrawItemState.Selected) != 0;
        using var brush = new SolidBrush(selected ? Current.Primary : combo.BackColor);
        e.Graphics.FillRectangle(brush, e.Bounds);
        var text = e.Index >= 0 && e.Index < combo.Items.Count ? combo.GetItemText(combo.Items[e.Index]) : combo.Text;
        TextRenderer.DrawText(e.Graphics, text, combo.Font, Rectangle.Inflate(e.Bounds, -4, 0), selected ? Color.White : combo.ForeColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    // ── Barras de desplazamiento y barra de título oscuras (Windows 10 1809+) ──────────

    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Control, string> NativeThemes = new();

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

    private static void ApplyTitleBar(Form form, bool dark)
    {
        void Set()
        {
            var value = dark ? 1 : 0;
            _ = DwmSetWindowAttribute(form.Handle, 20, ref value, sizeof(int));
        }
        if (form.IsHandleCreated) Set(); else form.HandleCreated += (_, _) => Set();
    }

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr hWnd, string? subAppName, string? subIdList);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}

/// <summary>Paleta de AOUpdate (TemaConfiguracion) más colores semánticos de estado.</summary>
public sealed record ThemePalette(
    bool IsDark, Color Background, Color Sidebar, Color Card, Color Input, Color Border, Color Text, Color Muted, Color Brand,
    Color Primary, Color PrimaryHover, Color PrimaryPressed, Color Hover, Color Pressed, Color Selected, Color Control, Color ControlHover,
    Color Success, Color Warning, Color Danger)
{
    public static ThemePalette Dark { get; } = new(
        true, Color.FromArgb(30, 30, 30), Color.FromArgb(37, 37, 40), Color.FromArgb(40, 40, 43), Color.FromArgb(30, 30, 30),
        Color.FromArgb(85, 91, 102), Color.WhiteSmoke, Color.FromArgb(180, 188, 200), Color.FromArgb(77, 166, 255),
        Color.FromArgb(15, 108, 189), Color.FromArgb(20, 125, 210), Color.FromArgb(12, 87, 153),
        Color.FromArgb(54, 54, 58), Color.FromArgb(65, 65, 69), Color.FromArgb(28, 52, 82), Color.FromArgb(52, 52, 56), Color.FromArgb(62, 62, 67),
        Color.FromArgb(52, 199, 123), Color.FromArgb(240, 180, 41), Color.FromArgb(176, 52, 52));

    public static ThemePalette Light { get; } = new(
        false, Color.FromArgb(247, 248, 250), Color.FromArgb(238, 241, 245), Color.White, Color.FromArgb(250, 251, 252),
        Color.FromArgb(205, 212, 222), Color.FromArgb(31, 31, 31), Color.FromArgb(77, 85, 95), Color.FromArgb(15, 108, 189),
        Color.FromArgb(15, 108, 189), Color.FromArgb(20, 125, 210), Color.FromArgb(12, 87, 153),
        Color.FromArgb(232, 239, 248), Color.FromArgb(220, 230, 242), Color.FromArgb(222, 236, 252), Color.FromArgb(236, 240, 245), Color.FromArgb(226, 233, 244),
        Color.FromArgb(5, 140, 90), Color.FromArgb(180, 83, 9), Color.FromArgb(185, 45, 45));

    public static ThemePalette HighContrast { get; } = new(
        false, SystemColors.Window, SystemColors.Window, SystemColors.Window, SystemColors.Window,
        SystemColors.WindowText, SystemColors.WindowText, SystemColors.WindowText, SystemColors.Highlight,
        SystemColors.Highlight, SystemColors.Highlight, SystemColors.Highlight,
        SystemColors.Highlight, SystemColors.Highlight, SystemColors.Highlight, SystemColors.Control, SystemColors.Highlight,
        SystemColors.WindowText, SystemColors.WindowText, SystemColors.WindowText);
}

