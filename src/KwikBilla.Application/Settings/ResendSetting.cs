namespace KwikBilla.Application.Settings
{
    public class ResendSetting
    {
        public const string SectionName = "Resend";
        public string ApiKey { get; set; } = null!;
        public string Host { get; set; } = null!;
        public string NoReply { get; set; } = null!;
        public string SupportEmail { get; set; } = null!;
        public string PlatformName { get; set; } = null!;
    }
}