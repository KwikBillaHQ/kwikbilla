using KwikBilla.Application.Messaging.Payloads.WhatsApp;

namespace KwikBilla.Application.Messaging.Incoming
{
    public class WhatsAppWebhook
    {
        public string Object { get; set; } = string.Empty;
        public List<WhatsAppEntry> Entry { get; set; } = [];

        public bool IsValid()
        {
            if (this is null) return false;

            if (Entry is null || Entry.Count == 0) return false;

            var changes = Entry[0].Changes;
            if (changes is null || changes.Count == 0) return false;

            var value = changes[0].Value;
            if (value?.Messages is null || value?.Statuses is null) return false;

            return true;
        }
    }
}