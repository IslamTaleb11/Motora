using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BusinessLayer.Services;

public interface IEmailDeliveryQueue
{
    void QueueVerificationEmail(string recipient, string token);
}

public sealed class EmailDeliveryQueue : IEmailDeliveryQueue
{
    private readonly Channel<VerificationEmail> _queue = Channel.CreateUnbounded<VerificationEmail>(
        new UnboundedChannelOptions { SingleReader = true, SingleWriter = false });

    public void QueueVerificationEmail(string recipient, string token)
    {
        if (!_queue.Writer.TryWrite(new VerificationEmail(recipient, token)))
            throw new InvalidOperationException("The verification email could not be queued.");
    }

    internal ChannelReader<VerificationEmail> Reader => _queue.Reader;
}

public sealed record VerificationEmail(string Recipient, string Token);

public sealed class EmailDeliveryBackgroundService : BackgroundService
{
    private readonly EmailDeliveryQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EmailDeliveryBackgroundService> _logger;

    public EmailDeliveryBackgroundService(
        EmailDeliveryQueue queue,
        IServiceScopeFactory scopeFactory,
        ILogger<EmailDeliveryBackgroundService> logger)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var email in _queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var emailService = scope.ServiceProvider.GetRequiredService<EmailService>();
                await emailService.SendVerificationEmail(email.Recipient, email.Token);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Verification email delivery failed for {Recipient}", email.Recipient);
            }
        }
    }
}
