namespace KwikBilla.Application.Settings
{
    public class PaystackSetting
    {
        public string BaseUrl { get; set; } = default!;
        public string PublicKey { get; set; } = default!;
        public string PrivateKey { get; set; } = default!;
        public string CallbackUrl { get; set; } = default!;
        public int PercentageCharge { get; set; }
    }
}