using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using LaVolpe.Buttons.Net;

namespace NszDesktop.Theme;

/// <summary>
/// Ayudas emergentes al estilo AOUpdate con la paleta Fluent: icono del botón, título en color de acento y descripción
/// debajo, fondo de tarjeta, borde fino y esquinas redondeadas (Windows 11). Se aplican solas a todos los
/// <see cref="ToolTip"/> que el diseñador deja en el contenedor <c>components</c> del formulario.
/// </summary>
public static partial class ThemeManager
{
    private const TextFormatFlags TipFormat = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix;
    private const int DwmWindowCornerPreference = 33, DwmBorderColor = 34, DwmRoundSmall = 3;
    private static readonly HashSet<ToolTip> StyledTips = new();
    private static readonly HashSet<IntPtr> RoundedTipWindows = new();
    private static readonly ConditionalWeakTable<LaVolpeButton, Tuple<Color, Image>> TipIcons = new();
    private static readonly Font TipTitleFont = new("Segoe UI Semibold", 9.5F);
    private static readonly Font TipTextFont = new("Segoe UI", 9F);

    private static readonly ConditionalWeakTable<Control, string> TipTitles = new();

    /// <summary>Asigna una ayuda con título propio (p. ej. la etiqueta de un campo). Los botones y casillas usan su texto.</summary>
    public static void SetToolTip(ToolTip tip, Control control, string? title, string text)
    {
        if (string.IsNullOrWhiteSpace(title)) TipTitles.Remove(control);
        else TipTitles.AddOrUpdate(control, title.Trim());
        tip.SetToolTip(control, text);
    }

    private static void StyleToolTips(Form form)
    {
        var field = form.GetType().GetField("components", BindingFlags.Instance | BindingFlags.NonPublic);
        if (field?.GetValue(form) is not IContainer container) return;
        foreach (var tip in container.Components.OfType<ToolTip>())
        {
            if (!StyledTips.Add(tip)) continue;
            tip.OwnerDraw = true;
            tip.InitialDelay = 500;
            tip.ReshowDelay = 200;
            tip.AutoPopDelay = 9000;
            tip.UseAnimation = false;
            tip.UseFading = false;
            tip.Popup += (_, e) => e.ToolTipSize = e.AssociatedControl is null ? e.ToolTipSize : MeasureTip(e.AssociatedControl, tip.GetToolTip(e.AssociatedControl) ?? "");
            tip.Draw += (_, e) => DrawTip(e);
            tip.Disposed += (_, _) => StyledTips.Remove(tip);
        }
    }

    private static int Scale(Control control, int value) => Math.Max(1, (int)Math.Round(value * control.DeviceDpi / 96.0));

    /// <summary>Título: el asignado con <see cref="SetToolTip"/>, o el texto del botón o casilla. Si coincide con la descripción, se omite.</summary>
    private static (string? Title, string Text, Image? Icon) TipContent(Control control, string text)
    {
        var button = control as LaVolpeButton;
        string? title = TipTitles.TryGetValue(control, out var own) ? own
            : button is not null ? button.Caption
            : control is CheckBox or RadioButton ? control.Text : null;
        title = title?.Replace("&", "").Trim();
        if (string.IsNullOrEmpty(title) || string.Equals(title, text.Trim(), StringComparison.CurrentCultureIgnoreCase)) title = null;
        return (title, text, button?.Picture is null ? null : TipIcon(button));
    }

    /// <summary>El icono del botón está teñido para su fondo (p. ej. negro sobre el acento); aquí se tiñe con el acento.</summary>
    private static Image TipIcon(LaVolpeButton button)
    {
        var color = Current.Brand;
        if (TipIcons.TryGetValue(button, out var cached) && cached.Item1 == color) return cached.Item2;
        var icon = Tint(Original(button, button.Picture!), color);
        TipIcons.AddOrUpdate(button, Tuple.Create(color, icon));
        return icon;
    }

    private static (int Pad, int PadY, int Icon, int Gap, int Max) TipMetrics(Control c) =>
        (Scale(c, 12), Scale(c, 9), Scale(c, 20), Scale(c, 10), Scale(c, 320));

    private static Size MeasureTip(Control control, string text)
    {
        var (title, body, icon) = TipContent(control, text);
        var (pad, padY, iconSize, gap, max) = TipMetrics(control);
        int iconSpace = icon is null ? 0 : iconSize + gap;
        var limit = new Size(max - 2 * pad - iconSpace, int.MaxValue);
        var bodySize = TextRenderer.MeasureText(body, TipTextFont, limit, TipFormat);
        var titleSize = title is null ? Size.Empty : TextRenderer.MeasureText(title, TipTitleFont, limit, TipFormat);
        int textWidth = Math.Max(bodySize.Width, titleSize.Width);
        int textHeight = bodySize.Height + (title is null ? 0 : titleSize.Height + Scale(control, 2));
        return new Size(2 * pad + iconSpace + textWidth, 2 * padY + Math.Max(icon is null ? 0 : iconSize, textHeight));
    }

    private static void DrawTip(DrawToolTipEventArgs e)
    {
        var control = e.AssociatedControl;
        if (control is null || control.IsDisposed) { e.DrawBackground(); e.DrawText(); return; }
        var p = Current;
        bool contrast = SystemInformation.HighContrast;
        Color back = contrast ? SystemColors.Info : p.IsDark ? Color.FromArgb(44, 44, 44) : Color.FromArgb(252, 252, 252);
        Color border = contrast ? SystemColors.InfoText : Blend(p.Border, p.Brand, p.IsDark ? 0.45 : 0.35);
        Color titleColor = contrast ? SystemColors.InfoText : p.Brand;
        Color textColor = contrast ? SystemColors.InfoText : p.Text;

        bool rounded = RoundTipWindow(e.Graphics, border);
        using (var brush = new SolidBrush(back)) e.Graphics.FillRectangle(brush, e.Bounds);
        if (!rounded)
        {
            using var pen = new Pen(border);
            e.Graphics.DrawRectangle(pen, e.Bounds.X, e.Bounds.Y, e.Bounds.Width - 1, e.Bounds.Height - 1);
        }

        var (title, body, icon) = TipContent(control, e.ToolTipText ?? "");
        var (pad, padY, iconSize, gap, _) = TipMetrics(control);
        int x = e.Bounds.X + pad, y = e.Bounds.Y + padY;
        if (icon is not null)
        {
            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            e.Graphics.DrawImage(icon, new Rectangle(x, y, iconSize, iconSize));
            x += iconSize + gap;
        }
        int width = Math.Max(1, e.Bounds.Right - pad - x);
        if (title is not null)
        {
            int h = TextRenderer.MeasureText(e.Graphics, title, TipTitleFont, new Size(width, int.MaxValue), TipFormat).Height;
            TextRenderer.DrawText(e.Graphics, title, TipTitleFont, new Rectangle(x, y, width, h), titleColor, TipFormat);
            y += h + Scale(control, 2);
        }
        TextRenderer.DrawText(e.Graphics, body, TipTextFont, new Rectangle(x, y, width, Math.Max(1, e.Bounds.Bottom - padY - y)), textColor, TipFormat);
    }

    /// <summary>
    /// Windows 11 redondea la ventana de la ayuda y le pone el borde de color; en Windows 10 falla y se dibuja un borde recto.
    /// El borde se fija en cada pintado porque cambia con el tema.
    /// </summary>
    private static bool RoundTipWindow(Graphics graphics, Color border)
    {
        IntPtr hwnd;
        var hdc = graphics.GetHdc();
        try { hwnd = WindowFromDC(hdc); }
        finally { graphics.ReleaseHdc(hdc); }
        if (hwnd == IntPtr.Zero) return false;
        if (!RoundedTipWindows.Contains(hwnd))
        {
            int corner = DwmRoundSmall;
            if (DwmSetWindowAttribute(hwnd, DwmWindowCornerPreference, ref corner, sizeof(int)) != 0) return false;
            RoundedTipWindows.Add(hwnd);
        }
        int colorRef = border.R | (border.G << 8) | (border.B << 16);
        return DwmSetWindowAttribute(hwnd, DwmBorderColor, ref colorRef, sizeof(int)) == 0;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr WindowFromDC(IntPtr hdc);
}
