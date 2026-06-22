using System.Drawing.Drawing2D;
using CoffeeDarkMatterIS.Models;

namespace CoffeeDarkMatterIS.UI;

public sealed class UserListView : UserControl
{
    private readonly FlowLayoutPanel listPanel = new();
    private UserAccount? selectedUser;
    private IReadOnlyList<UserAccount> users = [];

    public event EventHandler<UserAccount?>? SelectedUserChanged;

    public UserAccount? SelectedUser => selectedUser;

    public UserListView()
    {
        UiTheme.EnableDoubleBuffer(this);
        BackColor = UiTheme.Surface;
        Dock = DockStyle.Fill;

        listPanel.Dock = DockStyle.Fill;
        listPanel.AutoScroll = true;
        listPanel.FlowDirection = FlowDirection.TopDown;
        listPanel.WrapContents = false;
        listPanel.Padding = new Padding(4);
        listPanel.BackColor = UiTheme.Surface;
        Controls.Add(listPanel);
    }

    public void SetUsers(IEnumerable<UserAccount> items)
    {
        users = items.ToList();
        selectedUser = null;
        Rebuild();
        SelectedUserChanged?.Invoke(this, null);
    }

    public void SelectUser(UserAccount user)
    {
        selectedUser = user;
        Rebuild();
        SelectedUserChanged?.Invoke(this, user);
    }

    private void Rebuild()
    {
        listPanel.SuspendLayout();
        listPanel.Controls.Clear();

        foreach (var user in users)
        {
            listPanel.Controls.Add(CreateUserCard(user));
        }

        listPanel.ResumeLayout();
    }

    private Control CreateUserCard(UserAccount user)
    {
        var isSelected = selectedUser?.Id == user.Id;
        var card = new Panel
        {
            Width = Math.Max(280, listPanel.ClientSize.Width - 28),
            Height = 88,
            Margin = new Padding(0, 0, 0, 10),
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand,
            Tag = user
        };
        UiTheme.EnableDoubleBuffer(card);

        card.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
            using var path = UiTheme.CreateRoundedPath(rect, UiTheme.RadiusMedium);
            using var fill = new SolidBrush(isSelected ? UiTheme.Selected : UiTheme.Surface);
            using var pen = new Pen(isSelected ? UiTheme.Primary : UiTheme.Border, isSelected ? 2 : 1);
            e.Graphics.FillPath(fill, path);
            e.Graphics.DrawPath(pen, path);

            var nameRect = new Rectangle(18, 14, card.Width - 36, 24);
            TextRenderer.DrawText(e.Graphics, user.FullName, UiTheme.SubtitleFont, nameRect, UiTheme.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            var loginRect = new Rectangle(18, 40, card.Width - 120, 20);
            TextRenderer.DrawText(e.Graphics, user.Login, UiTheme.CaptionFont, loginRect, UiTheme.TextSecondary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            DrawBadge(e.Graphics, user.Role, new Point(18, 62), UiTheme.PrimarySoft, UiTheme.Primary);

            if (user.IsBlocked)
            {
                DrawBadge(e.Graphics, "Заблокирован", new Point(130, 62), Color.FromArgb(248, 228, 224), UiTheme.Blocked);
            }
            else if (user.FailedAttempts > 0)
            {
                DrawBadge(e.Graphics, $"Ошибок: {user.FailedAttempts}", new Point(130, 62), UiTheme.PrimarySoft, UiTheme.TextSecondary);
            }
        };

        card.Click += (_, _) =>
        {
            selectedUser = user;
            Rebuild();
            SelectedUserChanged?.Invoke(this, user);
        };

        card.Resize += (_, _) => card.Invalidate();
        listPanel.Resize += (_, _) => card.Width = Math.Max(280, listPanel.ClientSize.Width - 28);

        return card;
    }

    private static void DrawBadge(Graphics graphics, string text, Point location, Color backColor, Color foreColor)
    {
        var size = TextRenderer.MeasureText(text, UiTheme.CaptionFont);
        var rect = new Rectangle(location.X, location.Y, size.Width + 16, 22);
        using var path = UiTheme.CreateRoundedPath(rect, 11);
        using var fill = new SolidBrush(backColor);
        graphics.FillPath(fill, path);
        TextRenderer.DrawText(graphics, text, UiTheme.CaptionFont, rect, foreColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}
