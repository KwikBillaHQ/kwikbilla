using KwikBilla.Domain.Entities;

namespace KwikBilla.Application.Messaging.Payloads.WhatsApp
{
    public class WhatsAppStatus
    {
        public string Id { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Timestamp { get; set; } = string.Empty;

        public string Recipient_Id { get; set; } = string.Empty;
        public string Recipient_User_Id { get; set; } = string.Empty;

        public WhatsAppPricing? Pricing { get; set; }
        public List<WhatsAppStatusError> Errors { get; set; } = [];

        public WhatsAppMessageStatus MapToMessage()
        {
            var error = Errors.FirstOrDefault();

            return new WhatsAppMessageStatus
            {
                MessageId = Id,
                Status = Status,
                Timestamp = DateTimeOffset
                    .FromUnixTimeSeconds(long.Parse(Timestamp))
                    .UtcDateTime,
                RecipientId = Recipient_Id,
                ErrorTitle = error?.Title,
                ErrorMessage = error?.Message,
                ErrorDetails = error?.Error_Data?.Details,
                Href = error?.Href
            };
        }
    }
}
