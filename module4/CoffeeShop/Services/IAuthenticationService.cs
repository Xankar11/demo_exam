using CoffeeShop.Models;

namespace CoffeeShop.Services;

public interface IAuthenticationService
{
    Task<AuthenticationResult> AuthenticateAsync(string login, string password, IReadOnlyList<int> puzzleOrder);
}
