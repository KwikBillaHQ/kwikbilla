namespace KwikBilla.Application.Settings
{
    public class WhatsAppSetting
    {
        public const string SectionName = "WhatsApp";

        public string VerifyToken { get; set; } = default!;
        public string PhoneNumberId { get; set; } = default!;
        public string CloudApiUrl { get; set; } = default!;
        public string AppSecret { get; set; } = default!;
        public string AccessToken { get; set; } = default!;
        public string PublicNumber { get; set; } = default!;
    }
}