using Microsoft.Extensions.Configuration;

namespace ChangeOil.Common.Services.Configuration
{
    /// <summary>
    /// RabbitMQ settings shared by the main service (producer) and the Worker (consumer). Values come from the .env file.
    /// </summary>
    public class RabbitMqSettings
    {
        public string Host { get; init; } = string.Empty;
        public int Port { get; init; }
        public string Username { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public string EmailQueue { get; init; } = string.Empty;

        public static RabbitMqSettings FromConfiguration(IConfiguration configuration)
        {
            return new RabbitMqSettings
            {
                Host = configuration.GetRequiredValue("RABBITMQ_HOST"),
                Port = int.Parse(configuration.GetRequiredValue("RABBITMQ_PORT")),
                Username = configuration.GetRequiredValue("RABBITMQ_USER"),
                Password = configuration.GetRequiredValue("RABBITMQ_PASSWORD"),
                EmailQueue = configuration.GetRequiredValue("RABBITMQ_EMAIL_QUEUE")
            };
        }
    }
}
