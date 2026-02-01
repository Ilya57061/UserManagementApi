using System.Security.Cryptography;
using System.Text;
using Task4.Application.Abstractions;
using Task4.Domain.Entities;

namespace Task4.Infrastructure.Security;

public sealed class Sha256ConfirmTokenService : IConfirmTokenService
{
    private const int TokenBytes = 32;

    public string GenerateRawToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(TokenBytes);

        return Convert.ToBase64String(bytes);
    }

    public void SetUserToken(User user, string rawToken, DateTimeOffset expiresAt)
    {
        user.EmailConfirmTokenHash = Hash(rawToken);
        user.EmailConfirmTokenExpiresAt = expiresAt;
    }

    public bool Validate(User user, string rawToken)
    {
        if (string.IsNullOrWhiteSpace(user.EmailConfirmTokenHash) || user.EmailConfirmTokenExpiresAt is null)
        {
            return false;
        }

        if (user.EmailConfirmTokenExpiresAt.Value < DateTimeOffset.UtcNow)
        {
            return false;
        }

        var tokenHash = Hash(rawToken);

        return string.Equals(user.EmailConfirmTokenHash, tokenHash, StringComparison.Ordinal);
    }

    private static string Hash(string rawToken)
    {
        var bytes = Encoding.UTF8.GetBytes(rawToken);
        var hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }
}