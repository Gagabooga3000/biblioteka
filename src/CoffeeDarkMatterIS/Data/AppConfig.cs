using System.Text.Json;

namespace CoffeeDarkMatterIS.Data;

public static class AppConfig
{
    public static string GetConnectionString()
    {
        var settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(settingsPath))
        {
            throw new FileNotFoundException("Файл appsettings.json не найден.", settingsPath);
        }

        using var stream = File.OpenRead(settingsPath);
        using var document = JsonDocument.Parse(stream);
        var root = document.RootElement;

        if (!root.TryGetProperty("ConnectionStrings", out var section) ||
            !section.TryGetProperty("DefaultConnection", out var value))
        {
            throw new InvalidOperationException("В appsettings.json отсутствует ConnectionStrings:DefaultConnection.");
        }

        return value.GetString() ?? throw new InvalidOperationException("Строка подключения пуста.");
    }
}
