using CoffeeShop.Models;

namespace CoffeeShop.Services;

public interface IUserRepository
{
    Task<UserAccount?> GetByLoginAsync(string login);
    Task<List<UserAccount>> GetAllAsync();
    Task<int> RegisterFailureAsync(int userId);
    Task BlockAsync(int userId);
    Task ResetAttemptsAsync(int userId);
    Task UnblockAsync(int userId);
    Task<bool> ExistsLoginAsync(string login, int? excludeUserId);
    Task AddAsync(string login, string passwordHash, string role, string? fullName);
    Task UpdateAsync(int userId, string login, string? passwordHash, string role, string? fullName);
}
