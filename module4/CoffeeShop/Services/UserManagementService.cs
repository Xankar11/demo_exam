using CoffeeShop.Models;

namespace CoffeeShop.Services;

public sealed class UserManagementService : IUserManagementService
{
    private readonly IUserRepository _users;

    public UserManagementService(IUserRepository users)
    {
        _users = users;
    }

    public Task<List<UserAccount>> GetUsersAsync() => _users.GetAllAsync();

    public Task<bool> LoginExistsAsync(string login, int? excludeUserId) =>
        _users.ExistsLoginAsync(login, excludeUserId);

    public Task AddAsync(string login, string password, string role, string? fullName) =>
        _users.AddAsync(login.Trim(), PasswordHasher.Compute(password), role, fullName);

    public Task UpdateAsync(int userId, string login, string? password, string role, string? fullName)
    {
        var hash = string.IsNullOrWhiteSpace(password) ? null : PasswordHasher.Compute(password);
        return _users.UpdateAsync(userId, login.Trim(), hash, role, fullName);
    }

    public Task UnblockAsync(int userId) => _users.UnblockAsync(userId);
}
