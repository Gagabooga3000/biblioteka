namespace CoffeeDarkMatterIS.Models;

public sealed class UserAccount
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = UserRoles.User;
    public bool IsBlocked { get; set; }
    public int FailedAttempts { get; set; }
    public DateTime CreatedAt { get; set; }
}

public static class UserRoles
{
    public const string Admin = "Администратор";
    public const string User = "Пользователь";

    public static readonly string[] All = [Admin, User];
}
