namespace CoffeeDarkMatterIS.Models;

public sealed class AuthResult
{
    public bool IsSuccess { get; init; }
    public bool IsBlocked { get; init; }
    public UserAccount? User { get; init; }
    public string Message { get; init; } = string.Empty;

    public static AuthResult Success(UserAccount user) => new()
    {
        IsSuccess = true,
        User = user,
        Message = "Вы успешно авторизовались"
    };

    public static AuthResult Failure(string message, bool isBlocked = false) => new()
    {
        IsSuccess = false,
        IsBlocked = isBlocked,
        Message = message
    };
}
