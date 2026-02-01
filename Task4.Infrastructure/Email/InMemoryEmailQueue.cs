using System.Threading.Channels;
using Task4.Application.Abstractions;

namespace Task4.Infrastructure.Email;

public sealed class InMemoryEmailQueue : IEmailQueue
{
    private readonly Channel<EmailMessage> _channel = Channel.CreateUnbounded<EmailMessage>(
        new UnboundedChannelOptions { SingleReader = true, SingleWriter = false });

    public Task EnqueueAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        if (!_channel.Writer.TryWrite(message))
        {
            throw new InvalidOperationException("Unable to enqueue email message.");
        }

        return Task.CompletedTask;
    }

    internal IAsyncEnumerable<EmailMessage> DequeueAllAsync(CancellationToken cancellationToken)
    { 
       return _channel.Reader.ReadAllAsync(cancellationToken);
    }

}