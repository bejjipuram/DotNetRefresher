using System.Security.Cryptography;

namespace AuthenticationService.Helpers;

public static class PasswordHasher
{
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const int Iterations = 100_000;

    public static void HashPassword(string password, out string passwordHash, out string passwordSalt)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);

        passwordHash = Convert.ToBase64String(hash);
        passwordSalt = Convert.ToBase64String(salt);
    }

    public static bool VerifyPassword(string password, string passwordHash, string passwordSalt)
    {
        var saltBytes = Convert.FromBase64String(passwordSalt);
        var hashToCompare = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, Iterations, HashAlgorithmName.SHA256, KeySize);
        var currentHash = Convert.FromBase64String(passwordHash);

        return CryptographicOperations.FixedTimeEquals(hashToCompare, currentHash);
    }
}
