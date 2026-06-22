using System.Drawing.Drawing2D;

namespace CoffeeDarkMatterIS.UI;

public sealed class RoundedPanel : Panel
{
    public int CornerRadius { get; set; } = UiTheme.RadiusMedium;
    public Color BorderColor { get; set; } = UiTheme.Border;

    public RoundedPanel()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);
        BackColor = UiTheme.Surface;
        Padding = new Padding(20);
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        ApplyRoundedRegion();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var bounds = ClientRectangle;
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

        var rect = new Rectangle(0, 0, bounds.Width - 1, bounds.Height - 1);
        var radius = UiTheme.ClampRadius(rect, CornerRadius);
        using var path = UiTheme.CreateRoundedPath(rect, radius);
        using var fill = new SolidBrush(BackColor);
        using var pen = new Pen(BorderColor);
        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(pen, path);
    }

    private void ApplyRoundedRegion()
    {
        var bounds = ClientRectangle;
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        var radius = UiTheme.ClampRadius(bounds, CornerRadius);
        using var path = UiTheme.CreateRoundedPath(bounds, radius);
        Region = new Region(path);
    }
}
