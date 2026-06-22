using CoffeeDarkMatterIS.Data;
using CoffeeDarkMatterIS.Forms;

namespace CoffeeDarkMatterIS;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            var connectionString = AppConfig.GetConnectionString();
            var userRepository = new SqlUserRepository(connectionString);
            Application.Run(new LoginForm(userRepository));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось запустить приложение. Проверьте строку подключения к SQL Server.\n\n{ex.Message}",
                "Ошибка запуска",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
