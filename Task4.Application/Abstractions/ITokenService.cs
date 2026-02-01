using Task4.Domain.Entities;

namespace Task4.Application.Abstractions;

public interface ITokenService
{
    string CreateAccessToken(User user);
}