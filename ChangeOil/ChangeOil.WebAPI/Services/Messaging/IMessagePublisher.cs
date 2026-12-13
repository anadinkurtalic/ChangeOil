using ChangeOil.Model.Messages;

namespace ChangeOil.WebAPI.Services.Messaging
{
    /// <summary>
    /// Publishes messages to RabbitMQ. Processing them (e.g. actually sending the email) is done by a separate Worker service.
    /// </summary>
    public interface IMessagePublisher
    {
        Task PublishEmailAsync(EmailMessage message);
    }
}
