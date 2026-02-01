using Task4.Domain.Enums;

namespace Task4.Domain.Entities;

public class User
{
    public int Id { get; set; }

    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;

    public string PasswordHash { get; set; } = default!;

    public UserStatus Status { get; set; } = UserStatus.Unverified;

    public DateTimeOffset RegisteredAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? LastLoginAt { get; set; }

    public string? EmailConfirmTokenHash { get; set; }
    public DateTimeOffset? EmailConfirmTokenExpiresAt { get; set; }
}
