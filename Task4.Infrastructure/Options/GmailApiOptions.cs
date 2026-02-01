namespace Task4.Infrastructure.Options;

public sealed class GmailApiOptions
{
    public string ClientId { get; init; }
    public string ClientSecret { get; init; }
    public string RefreshToken { get; init; }
}

