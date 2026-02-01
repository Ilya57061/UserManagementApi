using Microsoft.Extensions.Hosting;
using Task4.Application.Abstractions;

namespace Task4.Infrastructure.Email;

public sealed class EmailBackgroundService : BackgroundService
{
    private readonly InMemoryEmailQueue _queue;
    private readonly IEmailSender _sender;

    public EmailBackgroundService(IEmailQueue queue, IEmailSender sender)
    {
        _queue = queue as InMemoryEmailQueue
            ?? throw new InvalidOperationException("InMemoryEmailQueue must be registered as IEmailQueue.");
        _sender = sender;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var message in _queue.DequeueAllAsync(stoppingToken))
        {
            try
            {
                await _sender.SendAsync(message, stoppingToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email send failed: {ex}");
            }
        }
    }
}
