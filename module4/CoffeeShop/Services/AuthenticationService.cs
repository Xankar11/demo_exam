using CoffeeShop.Models;

namespace CoffeeShop.Services;

public sealed class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository _users;
    private readonly IPuzzleService _puzzle;

    public AuthenticationService(IUserRepository users, IPuzzleService puzzle)
    {
        _users = users;
        _puzzle = puzzle;
    }

    public async Task<AuthenticationResult> AuthenticateAsync(string login, string password, IReadOnlyList<int> puzzleOrder)
    {
        var user = await _users.GetByLoginAsync(login);
        if (user is null)
        {
            return AuthenticationResult.Failure(LoginFailureKind.InvalidCredentials);
        }

        if (user.IsBlocked)
        {
            return AuthenticationResult.Failure(LoginFailureKind.Blocked);
        }

        var passwordIsValid = PasswordHasher.Compute(password) == user.PasswordHash;
        var puzzleIsValid = _puzzle.IsSolved(puzzleOrder);
        if (passwordIsValid && puzzleIsValid)
        {
            await _users.ResetAttemptsAsync(user.UserId);
            return AuthenticationResult.Success(user);
        }

        var attempts = await _users.RegisterFailureAsync(user.UserId);
        if (attempts >= 3)
        {
            await _users.BlockAsync(user.UserId);
            return AuthenticationResult.Failure(LoginFailureKind.Blocked);
        }

        return AuthenticationResult.Failure(
            passwordIsValid ? LoginFailureKind.InvalidPuzzle : LoginFailureKind.InvalidCredentials);
    }
}
