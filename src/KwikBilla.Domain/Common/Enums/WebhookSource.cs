using System.ComponentModel;

namespace KwikBilla.Domain.Common.Enums
{
    public enum WebhookSource
    {
        [Description("WhatsApp")]
        WhatsApp = 1,
        [Description("Paystack")]
        Paystack = 2
    }
}