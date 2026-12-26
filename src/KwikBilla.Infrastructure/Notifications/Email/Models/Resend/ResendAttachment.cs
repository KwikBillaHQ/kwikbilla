namespace KwikBilla.Infrastructure.Notifications.Email.Models.Resend
{
    public class ResendAttachment(string fileName, byte[] base64String, string contentType)
    {
        public string Filename { get; set; } = fileName;
        public byte[] Content { get; set; } = base64String;
        public string Content_type { get; set; } = contentType;
    }
}