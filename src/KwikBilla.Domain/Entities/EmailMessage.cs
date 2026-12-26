using KwikBilla.Domain.Common;

namespace KwikBilla.Domain.Entities
{
    public class EmailMessage : BaseEntity
    {
        public string To { get; private set; } = null!;
        public string Subject { get; private set; } = null!;
        public string Body { get; private set; } = null!;
        public int Attempts { get; private set; }
        public DateTime NextAttemptAt { get; private set; } = DateTime.UtcNow;
        public DateTime? SentAt { get; private set; }
        public List<EmailAttachment> Attachments { get; set; } = [];

        public static EmailMessage Create(string to, string subject, string body) => new()
        {
            To = to,
            Subject = subject,
            Body = body
        };

        public void MarkSent()
        {
            Body = string.Empty;
            SentAt = DateTime.UtcNow;
        }

        public void Attempt()
        {
            Attempts++;
        }

        public void SetNextAttempt(DateTime time)
        {
            NextAttemptAt = time;
        }
    }
}