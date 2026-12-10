namespace CoffeeShop.Models;

public enum LoginFailureKind
{
    None,
    InvalidCredentials,
    InvalidPuzzle,
    Blocked
}

public sealed class AuthenticationResult
{
    private AuthenticationResult(LoginFailureKind failureKind, UserAccount? user)
    {
        FailureKind = failureKind;
        User = user;
    }

    public LoginFailureKind FailureKind { get; }

    public UserAccount? User { get; }

    public bool IsSuccess => FailureKind == LoginFailureKind.None && User is not null;

    public static AuthenticationResult Success(UserAccount user) => new(LoginFailureKind.None, user);

    public static AuthenticationResult Failure(LoginFailureKind failureKind) => new(failureKind, null);
}
