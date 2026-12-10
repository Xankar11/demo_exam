using System.Security.Cryptography;
using System.Text;

namespace CoffeeShop.Services;

public static class PasswordHasher
{
    private const string Salt = "coffee_salt";

    public static string Compute(string password)
    {
        var saltedPassword = Encoding.UTF8.GetBytes(Salt + password);
        return Convert.ToHexString(SHA256.HashData(saltedPassword)).ToLowerInvariant();
    }
}
