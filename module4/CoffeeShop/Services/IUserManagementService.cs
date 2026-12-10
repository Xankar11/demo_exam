using CoffeeShop.Models;

namespace CoffeeShop.Services;

public interface IUserManagementService
{
    Task<List<UserAccount>> GetUsersAsync();
    Task<bool> LoginExistsAsync(string login, int? excludeUserId);
    Task AddAsync(string login, string password, string role, string? fullName);
    Task UpdateAsync(int userId, string login, string? password, string role, string? fullName);
    Task UnblockAsync(int userId);
}
