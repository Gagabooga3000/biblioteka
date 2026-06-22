using System.Drawing.Drawing2D;

namespace CoffeeDarkMatterIS.UI;

public static class UiTheme
{
    public static readonly Color Background = Color.FromArgb(245, 240, 234);
    public static readonly Color Surface = Color.FromArgb(255, 252, 248);
    public static readonly Color Primary = Color.FromArgb(125, 101, 72);
    public static readonly Color PrimaryHover = Color.FromArgb(143, 118, 86);
    public static readonly Color PrimarySoft = Color.FromArgb(237, 228, 216);
    public static readonly Color TextPrimary = Color.FromArgb(44, 36, 24);
    public static readonly Color TextSecondary = Color.FromArgb(122, 111, 99);
    public static readonly Color Border = Color.FromArgb(221, 211, 200);
    public static readonly Color InputBackground = Color.FromArgb(252, 250, 247);
    public static readonly Color Selected = Color.FromArgb(232, 220, 204);
    public static readonly Color Blocked = Color.FromArgb(196, 120, 108);

    public const int RadiusSmall = 8;
    public const int RadiusMedium = 12;
    public const int RadiusLarge = 16;

    public static Font TitleFont => new("Segoe UI", 20F, FontStyle.Bold);
    public static Font SubtitleFont => new("Segoe UI", 12F, FontStyle.Bold);
    public static Font BodyFont => new("Segoe UI", 10F);
    public static Font CaptionFont => new("Segoe UI", 9F);

    public static void ApplyForm(Form form)
    {
        form.BackColor = Background;
        form.Font = BodyFont;
        form.ForeColor = TextPrimary;
    }

    public static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
    {
        radius = ClampRadius(bounds, radius);
        var path = new GraphicsPath();
        if (radius <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        var diameter = radius * 2;
        var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));

        path.AddArc(arc, 180, 90);
        arc.X = bounds.Right - diameter;
        path.AddArc(arc, 270, 90);
        arc.Y = bounds.Bottom - diameter;
        path.AddArc(arc, 0, 90);
        arc.X = bounds.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static int ClampRadius(Rectangle bounds, int radius) =>
        Math.Max(0, Math.Min(radius, Math.Min(bounds.Width, bounds.Height) / 2));

    public static void EnableDoubleBuffer(Control control)
    {
        control.GetType()
            .GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?
            .SetValue(control, true, null);
    }

    public static RoundedPanel CreateCard(string? title = null, int padding = 20)
    {
        var card = new RoundedPanel
        {
            BackColor = Surface,
            BorderColor = Border,
            CornerRadius = RadiusLarge,
            Dock = DockStyle.Fill,
            Padding = new Padding(padding)
        };

        if (title is null)
        {
            return card;
        }

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        layout.Controls.Add(new Label
        {
            Text = title,
            Font = SubtitleFont,
            ForeColor = TextPrimary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 12),
            BackColor = Color.Transparent
        }, 0, 0);

        var content = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };
        layout.Controls.Add(content, 0, 1);
        card.Controls.Add(layout);
        card.Tag = content;
        return card;
    }

    public static Panel WrapInput(Control input, int height = 42)
    {
        var wrapper = new Panel
        {
            Height = height,
            BackColor = Color.Transparent,
            Padding = new Padding(1)
        };
        EnableDoubleBuffer(wrapper);

        if (input is TextBoxBase textBox)
        {
            textBox.BorderStyle = BorderStyle.None;
        }

        input.BackColor = InputBackground;
        input.ForeColor = TextPrimary;
        input.Font = BodyFont;
        input.Dock = DockStyle.Fill;

        wrapper.Controls.Add(input);
        wrapper.Paint += (_, e) =>
        {
            var rect = new Rectangle(0, 0, wrapper.Width - 1, wrapper.Height - 1);
            var radius = ClampRadius(rect, RadiusSmall);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            using var path = CreateRoundedPath(rect, radius);
            using var fill = new SolidBrush(InputBackground);
            using var pen = new Pen(Border);
            e.Graphics.FillPath(fill, path);
            e.Graphics.DrawPath(pen, path);
        };

        return wrapper;
    }

    public static Label CreateFieldLabel(string text) => new()
    {
        Text = text,
        ForeColor = TextSecondary,
        Font = CaptionFont,
        AutoSize = true,
        Margin = new Padding(2, 0, 0, 4),
        BackColor = Color.Transparent
    };
}
