using System.Drawing.Drawing2D;

namespace CoffeeDarkMatterIS.UI;

public sealed class RoundedButton : Control
{
    private bool isHovered;
    private bool isPressed;

    public bool IsPrimary { get; set; } = true;

    public RoundedButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        Cursor = Cursors.Hand;
        Font = UiTheme.BodyFont;
        Height = 42;
        MinimumSize = new Size(96, 42);
        TabStop = true;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        isHovered = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        isHovered = false;
        isPressed = false;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left)
        {
            isPressed = true;
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        isPressed = false;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var backColor = IsPrimary
            ? isPressed ? Color.FromArgb(108, 86, 62) : isHovered ? UiTheme.PrimaryHover : UiTheme.Primary
            : isPressed ? UiTheme.PrimarySoft : isHovered ? Color.FromArgb(245, 238, 228) : UiTheme.Surface;

        var foreColor = IsPrimary ? Color.White : UiTheme.TextPrimary;
        var borderColor = IsPrimary ? backColor : UiTheme.Border;

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = UiTheme.CreateRoundedPath(rect, UiTheme.RadiusSmall);
        using var fill = new SolidBrush(backColor);
        using var pen = new Pen(borderColor);
        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(pen, path);

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            rect,
            foreColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}
