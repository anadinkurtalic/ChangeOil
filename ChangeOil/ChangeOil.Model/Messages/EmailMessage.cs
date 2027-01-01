namespace ChangeOil.Model.Messages
{
    /// <summary>
    /// A message the main service (WebAPI) publishes to RabbitMQ; the Worker consumes it and sends it as an email.
    /// </summary>
    public class EmailMessage
    {
        public string To { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;

        /// <summary>Files sent with the email, e.g. the business report as PDF.</summary>
        public List<EmailAttachment> Attachments { get; set; } = new();
    }
}
