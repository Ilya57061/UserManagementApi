using Task4.Application.Abstractions;

namespace Task4.Infrastructure.Email;

public sealed class ConsoleEmailSender : IEmailSender
{
    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        Console.WriteLine("=== EMAIL (simulated) ===");
        Console.WriteLine($"TO: {message.To}");
        Console.WriteLine($"SUBJECT: {message.Subject}");
        Console.WriteLine(message.Body);
        Console.WriteLine("=========================");

        return Task.CompletedTask;
    }
}
