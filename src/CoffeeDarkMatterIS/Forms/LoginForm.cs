using CoffeeDarkMatterIS.Controls;
using CoffeeDarkMatterIS.Data;
using CoffeeDarkMatterIS.Models;
using CoffeeDarkMatterIS.Services;
using CoffeeDarkMatterIS.UI;

namespace CoffeeDarkMatterIS.Forms;

public sealed class LoginForm : Form
{
    private readonly IUserRepository userRepository;
    private readonly ErrorProvider errorProvider = new();
    private readonly TextBox loginTextBox = new();
    private readonly TextBox passwordTextBox = new();
    private readonly CaptchaPuzzleControl captchaControl = new();

    public LoginForm(IUserRepository userRepository)
    {
        this.userRepository = userRepository;
        Initialize();
    }

    private void Initialize()
    {
        UiTheme.ApplyForm(this);
        Text = "ООО «Кофейня Темная материя» - авторизация";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(860, 520);
        Padding = new Padding(24);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTheme.Background
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53));
        Controls.Add(root);

        var loginCard = CreateCardPanel(new Padding(28, 24, 28, 20), marginRight: 8);
        root.Controls.Add(loginCard, 0, 0);

        var leftPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 7,
            BackColor = UiTheme.Surface
        };
        leftPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        leftPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        leftPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        leftPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        loginCard.Controls.Add(leftPanel);

        leftPanel.Controls.Add(new Label
        {
            Text = "Вход в систему",
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.TextPrimary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 20),
            BackColor = UiTheme.Surface
        }, 0, 0);

        leftPanel.Controls.Add(CreateFieldLabel("Логин *"), 0, 1);
        loginTextBox.TabIndex = 0;
        leftPanel.Controls.Add(UiTheme.WrapInput(loginTextBox), 0, 2);

        leftPanel.Controls.Add(CreateFieldLabel("Пароль *", top: 12), 0, 3);
        passwordTextBox.UseSystemPasswordChar = true;
        passwordTextBox.TabIndex = 1;
        leftPanel.Controls.Add(UiTheme.WrapInput(passwordTextBox), 0, 4);

        var loginButton = new RoundedButton
        {
            Text = "Войти",
            Height = 44,
            Dock = DockStyle.Fill,
            TabIndex = 2,
            IsPrimary = true,
            Margin = new Padding(0, 16, 0, 0)
        };
        loginButton.Click += async (_, _) => await LoginAsync();
        leftPanel.Controls.Add(loginButton, 0, 5);

        leftPanel.Controls.Add(new Label
        {
            Text = "Тестовые данные: admin / admin123  ·  user / user123",
            AutoSize = true,
            ForeColor = UiTheme.TextSecondary,
            Font = UiTheme.CaptionFont,
            BackColor = UiTheme.Surface,
            Margin = new Padding(0, 14, 0, 0)
        }, 0, 6);

        var captchaCard = CreateCardPanel(new Padding(24, 24, 24, 20), marginLeft: 8);
        root.Controls.Add(captchaCard, 1, 0);

        var captchaLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            BackColor = UiTheme.Surface
        };
        captchaLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        captchaLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        captchaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        captchaCard.Controls.Add(captchaLayout);

        captchaLayout.Controls.Add(new Label
        {
            Text = "Соберите пазл",
            Font = UiTheme.SubtitleFont,
            ForeColor = UiTheme.TextPrimary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 6),
            BackColor = UiTheme.Surface
        }, 0, 0);

        captchaLayout.Controls.Add(new Label
        {
            Text = "Кликните по двум фрагментам, чтобы поменять их местами",
            ForeColor = UiTheme.TextSecondary,
            Font = UiTheme.CaptionFont,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 12),
            BackColor = UiTheme.Surface
        }, 0, 1);

        captchaLayout.Controls.Add(captchaControl, 0, 2);
    }

    private static RoundedPanel CreateCardPanel(Padding padding, int marginRight = 0, int marginLeft = 0) => new()
    {
        Dock = DockStyle.Fill,
        Padding = padding,
        Margin = new Padding(marginLeft, 0, marginRight, 0),
        CornerRadius = UiTheme.RadiusLarge
    };

    private static Label CreateFieldLabel(string text, int top = 0) => new()
    {
        Text = text,
        ForeColor = UiTheme.TextSecondary,
        Font = UiTheme.CaptionFont,
        AutoSize = true,
        Margin = new Padding(2, top, 0, 6),
        BackColor = UiTheme.Surface
    };

    private async Task LoginAsync()
    {
        errorProvider.Clear();
        var hasLogin = ValidationService.Required(loginTextBox, "Логин", errorProvider);
        var hasPassword = ValidationService.Required(passwordTextBox, "Пароль", errorProvider);
        if (!hasLogin || !hasPassword)
        {
            return;
        }

        if (!captchaControl.IsSolved())
        {
            var isBlocked = await userRepository.RegisterFailedAttemptAsync(loginTextBox.Text.Trim());
            captchaControl.Shuffle();
            var message = isBlocked
                ? "Вы заблокированы. Обратитесь к администратору."
                : "Пазл собран неверно. Попробуйте ещё раз.";
            MessageBox.Show(message, isBlocked ? "Блокировка" : "Ошибка капчи", MessageBoxButtons.OK,
                isBlocked ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
            return;
        }

        var result = await userRepository.AuthenticateAsync(loginTextBox.Text.Trim(), passwordTextBox.Text);
        if (!result.IsSuccess)
        {
            captchaControl.Shuffle();
            MessageBox.Show(result.Message, "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show(result.Message, "Авторизация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Hide();

        Form nextForm = result.User!.Role == UserRoles.Admin
            ? new AdminForm(userRepository, result.User)
            : new UserDashboardForm(result.User);
        nextForm.FormClosed += (_, _) => Close();
        nextForm.Show();
    }
}
