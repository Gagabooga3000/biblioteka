using CoffeeDarkMatterIS.Data;
using CoffeeDarkMatterIS.Models;
using CoffeeDarkMatterIS.UI;

namespace CoffeeDarkMatterIS.Forms;

public sealed class AdminForm : Form
{
    private readonly IUserRepository userRepository;
    private readonly UserListView userList = new();
    private readonly TextBox loginTextBox = new();
    private readonly TextBox passwordTextBox = new();
    private readonly TextBox fullNameTextBox = new();
    private readonly ComboBox roleComboBox = new();
    private readonly CheckBox blockedCheckBox = new();
    private readonly NumericUpDown attemptsBox = new();
    private int selectedUserId;

    public AdminForm(IUserRepository userRepository, UserAccount currentUser)
    {
        this.userRepository = userRepository;
        Initialize(currentUser);
        _ = LoadUsersAsync();
    }

    private void Initialize(UserAccount currentUser)
    {
        UiTheme.ApplyForm(this);
        Text = "ООО «Кофейня Темная материя» - администрирование пользователей";
        MinimumSize = new Size(1020, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Padding = new Padding(20);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            BackColor = UiTheme.Background
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        Controls.Add(root);

        var listCard = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            Margin = new Padding(0, 0, 10, 0),
            CornerRadius = UiTheme.RadiusLarge
        };
        root.Controls.Add(listCard, 0, 0);

        var listLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            BackColor = UiTheme.Surface
        };
        listLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        listCard.Controls.Add(listLayout);

        listLayout.Controls.Add(new Label
        {
            Text = "Пользователи",
            Font = UiTheme.SubtitleFont,
            ForeColor = UiTheme.TextPrimary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 14),
            BackColor = UiTheme.Surface
        }, 0, 0);

        userList.SelectedUserChanged += (_, user) => FillSelectedUser(user);
        listLayout.Controls.Add(userList, 0, 1);

        var editorCard = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            Margin = new Padding(10, 0, 0, 0),
            CornerRadius = UiTheme.RadiusLarge
        };
        root.Controls.Add(editorCard, 1, 0);

        var editor = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 14,
            BackColor = UiTheme.Surface
        };
        editor.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        for (var i = 0; i < 11; i++) editor.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        editor.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        editorCard.Controls.Add(editor);

        editor.Controls.Add(new Label
        {
            Text = $"Администратор: {currentUser.FullName}",
            Font = UiTheme.SubtitleFont,
            ForeColor = UiTheme.TextPrimary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 18),
            BackColor = UiTheme.Surface
        }, 0, 0);

        AddField(editor, "Логин", loginTextBox, 1);
        AddField(editor, "Пароль", passwordTextBox, 3);
        AddField(editor, "ФИО", fullNameTextBox, 5);

        roleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        roleComboBox.Items.AddRange(UserRoles.All);
        roleComboBox.SelectedIndex = 1;
        roleComboBox.FlatStyle = FlatStyle.Flat;
        roleComboBox.BackColor = UiTheme.InputBackground;
        roleComboBox.ForeColor = UiTheme.TextPrimary;
        AddField(editor, "Роль", roleComboBox, 7);

        blockedCheckBox.Text = "Пользователь заблокирован";
        blockedCheckBox.ForeColor = UiTheme.TextPrimary;
        blockedCheckBox.BackColor = UiTheme.Surface;
        blockedCheckBox.AutoSize = true;
        blockedCheckBox.Margin = new Padding(2, 8, 0, 8);
        editor.Controls.Add(blockedCheckBox, 0, 9);

        attemptsBox.Minimum = 0;
        attemptsBox.Maximum = 3;
        attemptsBox.BorderStyle = BorderStyle.None;
        attemptsBox.BackColor = UiTheme.InputBackground;
        attemptsBox.ForeColor = UiTheme.TextPrimary;
        AddField(editor, "Ошибки входа", attemptsBox, 10);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = UiTheme.Surface,
            Padding = new Padding(0, 8, 0, 0)
        };

        var addButton = CreateButton("Добавить", true);
        var updateButton = CreateButton("Изменить", false);
        var unblockButton = CreateButton("Разблокировать", false);
        var refreshButton = CreateButton("Обновить", false);
        addButton.Click += async (_, _) => await AddUserAsync();
        updateButton.Click += async (_, _) => await UpdateUserAsync();
        unblockButton.Click += async (_, _) => await UnblockUserAsync();
        refreshButton.Click += async (_, _) => await LoadUsersAsync();
        buttonPanel.Controls.AddRange([addButton, updateButton, unblockButton, refreshButton]);
        editor.Controls.Add(buttonPanel, 0, 13);
    }

    private static void AddField(TableLayoutPanel panel, string label, Control control, int row)
    {
        panel.Controls.Add(UiTheme.CreateFieldLabel(label), 0, row);
        panel.Controls.Add(UiTheme.WrapInput(control), 0, row + 1);
    }

    private static RoundedButton CreateButton(string text, bool primary) => new()
    {
        Text = text,
        IsPrimary = primary,
        AutoSize = true,
        Width = 120,
        Margin = new Padding(0, 0, 8, 8)
    };

    private async Task LoadUsersAsync()
    {
        try
        {
            userList.SetUsers(await userRepository.GetAllAsync());
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось загрузить пользователей. {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FillSelectedUser(UserAccount? user)
    {
        if (user is null)
        {
            return;
        }

        selectedUserId = user.Id;
        loginTextBox.Text = user.Login;
        passwordTextBox.Text = user.Password;
        fullNameTextBox.Text = user.FullName;
        roleComboBox.SelectedItem = user.Role;
        blockedCheckBox.Checked = user.IsBlocked;
        attemptsBox.Value = Math.Min(user.FailedAttempts, 3);
    }

    private async Task AddUserAsync()
    {
        if (!ValidateUserFields()) return;

        var login = loginTextBox.Text.Trim();
        if (await userRepository.GetByLoginAsync(login) is not null)
        {
            MessageBox.Show("Пользователь с указанным логином уже существует.", "Проверка логина", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await userRepository.AddAsync(ReadFormUser(0));
        await LoadUsersAsync();
        MessageBox.Show("Пользователь добавлен.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private async Task UpdateUserAsync()
    {
        if (selectedUserId == 0)
        {
            MessageBox.Show("Выберите пользователя для изменения.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!ValidateUserFields()) return;

        var existing = await userRepository.GetByLoginAsync(loginTextBox.Text.Trim());
        if (existing is not null && existing.Id != selectedUserId)
        {
            MessageBox.Show("Пользователь с указанным логином уже существует.", "Проверка логина", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await userRepository.UpdateAsync(ReadFormUser(selectedUserId));
        await LoadUsersAsync();
        MessageBox.Show("Данные пользователя изменены.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private async Task UnblockUserAsync()
    {
        if (selectedUserId == 0)
        {
            MessageBox.Show("Выберите пользователя для разблокировки.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await userRepository.UnblockAsync(selectedUserId);
        await LoadUsersAsync();
        MessageBox.Show("Блокировка снята.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private bool ValidateUserFields()
    {
        if (string.IsNullOrWhiteSpace(loginTextBox.Text) || string.IsNullOrWhiteSpace(passwordTextBox.Text) || string.IsNullOrWhiteSpace(fullNameTextBox.Text))
        {
            MessageBox.Show("Заполните логин, пароль и ФИО.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (roleComboBox.SelectedItem is null)
        {
            MessageBox.Show("Выберите роль пользователя.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    private UserAccount ReadFormUser(int id) => new()
    {
        Id = id,
        Login = loginTextBox.Text.Trim(),
        Password = passwordTextBox.Text,
        FullName = fullNameTextBox.Text.Trim(),
        Role = roleComboBox.SelectedItem?.ToString() ?? UserRoles.User,
        IsBlocked = blockedCheckBox.Checked,
        FailedAttempts = (int)attemptsBox.Value
    };
}
