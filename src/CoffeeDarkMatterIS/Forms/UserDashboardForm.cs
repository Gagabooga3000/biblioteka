using CoffeeDarkMatterIS.Models;
using CoffeeDarkMatterIS.UI;

namespace CoffeeDarkMatterIS.Forms;

public sealed class UserDashboardForm : Form
{
    public UserDashboardForm(UserAccount user)
    {
        UiTheme.ApplyForm(this);
        Text = "ООО «Кофейня Темная материя» - рабочий стол пользователя";
        MinimumSize = new Size(720, 440);
        StartPosition = FormStartPosition.CenterScreen;
        Padding = new Padding(28);

        var card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(36),
            CornerRadius = UiTheme.RadiusLarge
        };
        Controls.Add(card);

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            BackColor = UiTheme.Surface
        };
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        card.Controls.Add(panel);

        panel.Controls.Add(new Label
        {
            Text = $"Здравствуйте, {user.FullName}",
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.TextPrimary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 16),
            BackColor = UiTheme.Surface
        }, 0, 0);

        var infoCard = new Panel
        {
            Dock = DockStyle.Top,
            Height = 96,
            BackColor = UiTheme.PrimarySoft,
            Padding = new Padding(20, 16, 20, 16),
            Margin = new Padding(0, 0, 0, 16)
        };
        infoCard.Paint += (_, e) =>
        {
            var rect = new Rectangle(0, 0, infoCard.Width - 1, infoCard.Height - 1);
            var radius = UiTheme.ClampRadius(rect, UiTheme.RadiusMedium);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var path = UiTheme.CreateRoundedPath(rect, radius);
            using var fill = new SolidBrush(UiTheme.PrimarySoft);
            e.Graphics.FillPath(fill, path);
        };
        infoCard.Controls.Add(new Label
        {
            Text = "Роль: Пользователь",
            Font = UiTheme.SubtitleFont,
            ForeColor = UiTheme.TextPrimary,
            Dock = DockStyle.Top,
            AutoSize = true,
            BackColor = UiTheme.Surface
        });
        infoCard.Controls.Add(new Label
        {
            Text = "Доступен просмотр рабочего стола. Администрирование пользователей недоступно.",
            Font = UiTheme.BodyFont,
            ForeColor = UiTheme.TextSecondary,
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(0, 8, 0, 0),
            BackColor = UiTheme.Surface
        });
        panel.Controls.Add(infoCard, 0, 1);
    }
}
