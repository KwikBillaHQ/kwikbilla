namespace KwikBilla.Application.Messaging.Payloads.WhatsApp
{
    public class WhatsAppPricing
    {
        public bool Billable { get; set; }
        public string Pricing_Model { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
    }
}