using System.Drawing.Drawing2D;

namespace NszDesktop.Controls;

public sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
{
    public DarkMenuRenderer() : base(new DarkMenuColors())
    {
        RoundedEdges = false;
    }

    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
    {
        using var pen = new Pen(Color.FromArgb(62, 62, 66));
        e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
    }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        if (!e.Item.Selected || !e.Item.Enabled) return;
        var bounds = new Rectangle(2, 1, e.Item.Width - 4, e.Item.Height - 2);
        using var path = RoundedPath(bounds, 5);
        using var brush = new SolidBrush(Color.FromArgb(62, 62, 66));
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.FillPath(brush, path);
    }

    private static GraphicsPath RoundedPath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        var diameter = radius * 2;
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal sealed class DarkMenuColors : ProfessionalColorTable
{
    public override Color MenuBorder => Color.FromArgb(62, 62, 66);
    public override Color MenuItemSelected => Color.FromArgb(62, 62, 66);
    public override Color MenuItemBorder => Color.Transparent;
    public override Color ToolStripDropDownBackground => Color.FromArgb(40, 40, 43);
    public override Color ImageMarginGradientBegin => Color.FromArgb(40, 40, 43);
    public override Color ImageMarginGradientMiddle => Color.FromArgb(40, 40, 43);
    public override Color ImageMarginGradientEnd => Color.FromArgb(40, 40, 43);
    public override Color ToolStripGradientBegin => Color.FromArgb(40, 40, 43);
    public override Color ToolStripGradientMiddle => Color.FromArgb(40, 40, 43);
    public override Color ToolStripGradientEnd => Color.FromArgb(40, 40, 43);
}
