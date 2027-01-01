namespace KwikBilla.Application.Messaging.Payloads.Paystack
{
    public class PaystackData
    {
        public long Id { get; set; }
        public string Reference { get; set; } = default!;
        public string Status { get; set; } = default!;
        public int Amount { get; set; }
        public string Currency { get; set; } = default!;
        public string Transfer_code { get; set; } = default!;
    }
}