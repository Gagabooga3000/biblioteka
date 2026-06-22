using CoffeeDarkMatterIS.Models;
using Microsoft.Data.SqlClient;

namespace CoffeeDarkMatterIS.Data;

public sealed class SqlUserRepository(string connectionString) : IUserRepository
{
    private const string InvalidCredentialsMessage = "Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные";
    private const string BlockedMessage = "Вы заблокированы. Обратитесь к администратору";

    public async Task<AuthResult> AuthenticateAsync(string login, string password)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        const string sql = """
            SELECT Id, Login, Password, FullName, Role, IsBlocked, FailedAttempts, CreatedAt
            FROM dbo.Users
            WHERE Login = @Login;
            """;

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Login", login);

        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return AuthResult.Failure(InvalidCredentialsMessage);
        }

        var user = MapUser(reader);
        if (user.IsBlocked)
        {
            return AuthResult.Failure(BlockedMessage, true);
        }

        if (!string.Equals(user.Password, password, StringComparison.Ordinal))
        {
            await reader.CloseAsync();
            var isBlocked = await RegisterFailedAttemptAsync(login);
            return AuthResult.Failure(isBlocked ? BlockedMessage : InvalidCredentialsMessage, isBlocked);
        }

        await reader.CloseAsync();
        await ResetAttemptsAsync(user.Id);
        user.FailedAttempts = 0;
        return AuthResult.Success(user);
    }

    public async Task<bool> RegisterFailedAttemptAsync(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            return false;
        }

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        const string sql = """
            UPDATE dbo.Users
            SET FailedAttempts = CASE WHEN FailedAttempts < 3 THEN FailedAttempts + 1 ELSE FailedAttempts END,
                IsBlocked = CASE WHEN FailedAttempts >= 2 THEN 1 ELSE IsBlocked END
            WHERE Login = @Login;

            SELECT IsBlocked
            FROM dbo.Users
            WHERE Login = @Login;
            """;

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Login", login);
        var result = await command.ExecuteScalarAsync();
        return result is true;
    }

    public async Task<IReadOnlyList<UserAccount>> GetAllAsync()
    {
        var result = new List<UserAccount>();
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        const string sql = """
            SELECT Id, Login, Password, FullName, Role, IsBlocked, FailedAttempts, CreatedAt
            FROM dbo.Users
            ORDER BY Id;
            """;

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(MapUser(reader));
        }

        return result;
    }

    public async Task<UserAccount?> GetByLoginAsync(string login)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        const string sql = """
            SELECT Id, Login, Password, FullName, Role, IsBlocked, FailedAttempts, CreatedAt
            FROM dbo.Users
            WHERE Login = @Login;
            """;

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Login", login);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapUser(reader) : null;
    }

    public async Task AddAsync(UserAccount user)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        const string sql = """
            INSERT INTO dbo.Users (Login, Password, FullName, Role, IsBlocked, FailedAttempts)
            VALUES (@Login, @Password, @FullName, @Role, @IsBlocked, @FailedAttempts);
            """;

        await using var command = new SqlCommand(sql, connection);
        FillParameters(command, user);
        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateAsync(UserAccount user)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        const string sql = """
            UPDATE dbo.Users
            SET Login = @Login,
                Password = @Password,
                FullName = @FullName,
                Role = @Role,
                IsBlocked = @IsBlocked,
                FailedAttempts = @FailedAttempts
            WHERE Id = @Id;
            """;

        await using var command = new SqlCommand(sql, connection);
        FillParameters(command, user);
        command.Parameters.AddWithValue("@Id", user.Id);
        await command.ExecuteNonQueryAsync();
    }

    public async Task UnblockAsync(int userId)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        const string sql = """
            UPDATE dbo.Users
            SET IsBlocked = 0, FailedAttempts = 0
            WHERE Id = @Id;
            """;

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", userId);
        await command.ExecuteNonQueryAsync();
    }

    private async Task ResetAttemptsAsync(int userId)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        const string sql = "UPDATE dbo.Users SET FailedAttempts = 0 WHERE Id = @Id;";
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", userId);
        await command.ExecuteNonQueryAsync();
    }

    private static UserAccount MapUser(SqlDataReader reader)
    {
        return new UserAccount
        {
            Id = reader.GetInt32(0),
            Login = reader.GetString(1),
            Password = reader.GetString(2),
            FullName = reader.GetString(3),
            Role = reader.GetString(4),
            IsBlocked = reader.GetBoolean(5),
            FailedAttempts = reader.GetInt32(6),
            CreatedAt = reader.GetDateTime(7)
        };
    }

    private static void FillParameters(SqlCommand command, UserAccount user)
    {
        command.Parameters.AddWithValue("@Login", user.Login);
        command.Parameters.AddWithValue("@Password", user.Password);
        command.Parameters.AddWithValue("@FullName", user.FullName);
        command.Parameters.AddWithValue("@Role", user.Role);
        command.Parameters.AddWithValue("@IsBlocked", user.IsBlocked);
        command.Parameters.AddWithValue("@FailedAttempts", user.FailedAttempts);
    }
}
