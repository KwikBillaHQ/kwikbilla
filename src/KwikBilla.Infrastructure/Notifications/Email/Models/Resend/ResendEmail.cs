using KwikBilla.Domain.Common;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace KwikBilla.Infrastructure.Notifications.Email.Models.Resend
{
    public class ResendEmail(string sender, string recipient)
    {
        private static readonly JsonSerializerOptions serializerOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public string From { get; private set; } = sender;
        public string To { get; private set; } = recipient;
        public string Subject { get; private set; } = string.Empty;
        public string Text { get; private set; } = null!;
        public string Html { get; private set; } = null!;
        public List<ResendAttachment> Attachments { get; private set; } = [];

        public ResendEmail WithSubject(string subject)
        {
            Subject = subject;
            return this;
        }

        public ResendEmail WithText(string text)
        {
            Text = text;
            return this;
        }

        public ResendEmail WithHtml(string html)
        {
            Html = html;
            return this;
        }

        public ResendEmail WithAttachment(string fileName, 
            byte[] base64Content, 
            string contentType)
        {
            Attachments.Add(new ResendAttachment(fileName, base64Content, contentType));
            return this;
        }

        public string Build()
        {
            if (string.IsNullOrWhiteSpace(From))
            {
                throw new DomainException("Email sender address is required.");
            }

            if (string.IsNullOrWhiteSpace(To))
            {
                throw new DomainException("Email recipient address is required.");
            }

            if (string.IsNullOrWhiteSpace(Text) && string.IsNullOrWhiteSpace(Html))
            {
                throw new DomainException("Email body is required.");
            }

            if(Attachments.Count > 0 && Attachments.Any(a => 
                string.IsNullOrWhiteSpace(a.Filename) || 
                a.Content.Length <= 0 || 
                string.IsNullOrWhiteSpace(a.Content_type)))
            {
                throw new DomainException("Invalid email attachment.");
            }

            return JsonSerializer.Serialize(this, serializerOptions);
        }
    }
}