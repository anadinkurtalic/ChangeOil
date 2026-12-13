using ChangeOil.Model.Messages;

namespace ChangeOil.Worker.Services
{
    public interface IEmailSender
    {
        Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
    }
}
