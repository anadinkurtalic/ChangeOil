using System.Text.Json;
using ChangeOil.Common.Services.Configuration;
using ChangeOil.Model.Messages;
using RabbitMQ.Client;

namespace ChangeOil.WebAPI.Services.Messaging
{
    public class RabbitMqMessagePublisher : IMessagePublisher
    {
        private readonly RabbitMqSettings _settings;

        public RabbitMqMessagePublisher(RabbitMqSettings settings)
        {
            _settings = settings;
        }

        public async Task PublishEmailAsync(EmailMessage message)
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.Host,
                Port = _settings.Port,
                UserName = _settings.Username,
                Password = _settings.Password
            };

            await using var connection = await factory.CreateConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();

            // The queue is durable so messages are not lost if RabbitMQ or the Worker restarts.
            await channel.QueueDeclareAsync(
                queue: _settings.EmailQueue,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            var body = JsonSerializer.SerializeToUtf8Bytes(message);
            var properties = new BasicProperties
            {
                Persistent = true,
                ContentType = "application/json"
            };

            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: _settings.EmailQueue,
                mandatory: false,
                basicProperties: properties,
                body: body);
        }
    }
}
