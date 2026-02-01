namespace Task4.Infrastructure.Options;

public sealed class SmtpOptions
{
    public string Provider { get; init; } 
    public string FromName { get; init; } 
    public string FromEmail { get; init; } 
    public string Host { get; init; }
    public int Port { get; init; }
    public bool UseSsl { get; init; }
    public bool UseStartTls { get; init; }
    public string Username { get; init; } 
    public string Password { get; init; }

    public GmailApiOptions Gmail { get; init; }

}
