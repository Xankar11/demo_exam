namespace CoffeeShop.Models;

public class UserAccount
{
    public int UserId { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public bool IsBlocked { get; set; }
    public int FailedAttempts { get; set; }
    public DateTime CreatedAt { get; set; }

    public string DisplayName => string.IsNullOrWhiteSpace(FullName) ? Login : FullName!;
}
