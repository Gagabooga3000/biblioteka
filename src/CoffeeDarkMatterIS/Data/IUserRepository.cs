using CoffeeDarkMatterIS.Models;

namespace CoffeeDarkMatterIS.Data;

public interface IUserRepository
{
    Task<AuthResult> AuthenticateAsync(string login, string password);
    Task<bool> RegisterFailedAttemptAsync(string login);
    Task<IReadOnlyList<UserAccount>> GetAllAsync();
    Task<UserAccount?> GetByLoginAsync(string login);
    Task AddAsync(UserAccount user);
    Task UpdateAsync(UserAccount user);
    Task UnblockAsync(int userId);
}
