using System.Net;
using System.Net.Mail;
using ChangeOil.Common.Services.Configuration;
using ChangeOil.Model.Messages;

namespace ChangeOil.Worker.Services
{
    /// <summary>
    /// Sends an email through an SMTP server. The SMTP_* settings are read from the .env file at send time,
    /// so the Worker runs even when SMTP is not configured; such messages are only logged as failed.
    /// </summary>
    public class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<SmtpEmailSender> _logger;

        public SmtpEmailSender(IConfiguration configuration, ILogger<SmtpEmailSender> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
        {
            var host = _configuration.GetRequiredValue("SMTP_HOST");
            var port = int.Parse(_configuration.GetRequiredValue("SMTP_PORT"));
            var username = _configuration.GetRequiredValue("SMTP_USERNAME");
            var password = _configuration.GetRequiredValue("SMTP_PASSWORD");
            var useSsl = bool.Parse(_configuration.GetRequiredValue("SMTP_USE_SSL"));
            var sender = _configuration.GetRequiredValue("SMTP_SENDER");

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = useSsl,
                Credentials = new NetworkCredential(username, password)
            };

            using var mail = new MailMessage(new MailAddress(sender, "ChangeOil"), new MailAddress(message.To))
            {
                Subject = message.Subject,
                Body = message.Body
            };

            // The attachments keep their streams open until the mail is sent and disposed.
            foreach (var attachment in message.Attachments)
            {
                mail.Attachments.Add(new Attachment(new MemoryStream(attachment.Content), attachment.FileName, attachment.ContentType));
            }

            await client.SendMailAsync(mail, cancellationToken);

            _logger.LogInformation("Email '{Subject}' was sent to {To}.", message.Subject, message.To);
        }
    }
}
