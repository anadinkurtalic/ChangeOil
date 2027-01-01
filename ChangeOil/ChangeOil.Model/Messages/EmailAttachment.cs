namespace ChangeOil.Model.Messages
{
    /// <summary>A file attached to an <see cref="EmailMessage"/>; the content is sent to RabbitMQ as base64 JSON.</summary>
    public class EmailAttachment
    {
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public byte[] Content { get; set; } = Array.Empty<byte>();
    }
}
