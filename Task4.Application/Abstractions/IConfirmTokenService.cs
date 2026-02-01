using Task4.Domain.Entities;

namespace Task4.Application.Abstractions;

public interface IConfirmTokenService
{
    string GenerateRawToken();
    void SetUserToken(User user, string rawToken, DateTimeOffset expiresAt);
    bool Validate(User user, string rawToken);
}