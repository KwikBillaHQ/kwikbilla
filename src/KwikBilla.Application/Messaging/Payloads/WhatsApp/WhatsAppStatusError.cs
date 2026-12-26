namespace KwikBilla.Application.Messaging.Payloads.WhatsApp
{
    public class WhatsAppStatusError
    {
        public int Code { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public WhatsAppErrorData? Error_Data { get; set; }
        public string? Href { get; set; }
    }
}