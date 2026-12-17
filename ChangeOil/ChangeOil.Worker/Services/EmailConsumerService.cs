using System.Text.Json;
using ChangeOil.Common.Services.Configuration;
using ChangeOil.Model.Messages;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ChangeOil.Worker.Services
{
    /// <summary>
    /// Listens to the RabbitMQ email queue and sends every message through <see cref="IEmailSender"/>.
    /// If RabbitMQ is unavailable (e.g. still starting up), the connection is retried.
    /// </summary>
    public class EmailConsumerService : BackgroundService
    {
        private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(5);

        private readonly RabbitMqSettings _settings;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<EmailConsumerService> _logger;

        public EmailConsumerService(RabbitMqSettings settings, IEmailSender emailSender, ILogger<EmailConsumerService> logger)
        {
            _settings = settings;
            _emailSender = emailSender;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ConsumeAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Connection to RabbitMQ could not be established or was lost. Retrying in {Seconds} s.", RetryDelay.TotalSeconds);
                    await Task.Delay(RetryDelay, stoppingToken);
                }
            }
        }

        private async Task ConsumeAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.Host,
                Port = _settings.Port,
                UserName = _settings.Username,
                Password = _settings.Password
            };

            await using var connection = await factory.CreateConnectionAsync(stoppingToken);
            await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

            await channel.QueueDeclareAsync(
                queue: _settings.EmailQueue,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: stoppingToken);

            // One message at a time, so a slow or failing message does not pile up in memory.
            await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, cancellationToken: stoppingToken);

            var connectionLost = new TaskCompletionSource();
            connection.ConnectionShutdownAsync += (_, _) =>
            {
                connectionLost.TrySetResult();
                return Task.CompletedTask;
            };

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (_, args) =>
            {
                try
                {
                    var message = JsonSerializer.Deserialize<EmailMessage>(args.Body.Span)
                        ?? throw new InvalidOperationException("The message is empty.");

                    await _emailSender.SendAsync(message, stoppingToken);
                    await channel.BasicAckAsync(args.DeliveryTag, multiple: false, cancellationToken: stoppingToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogError(ex, "Processing the email message failed. The message is discarded.");
                    await channel.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: false, cancellationToken: stoppingToken);
                }
            };

            await channel.BasicConsumeAsync(_settings.EmailQueue, autoAck: false, consumer, stoppingToken);
            _logger.LogInformation("Worker is listening on queue '{Queue}'.", _settings.EmailQueue);

            await using (stoppingToken.Register(() => connectionLost.TrySetCanceled(stoppingToken)))
            {
                await connectionLost.Task;
            }

            throw new InvalidOperationException("The connection to RabbitMQ was lost.");
        }
    }
}
