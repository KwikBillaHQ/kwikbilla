namespace KwikBilla.Application.Settings
{
    public class AppSettings
    {
        public JwtSetting Jwt { get; set; } = default!;
        public AdminSetting Admin { get; set; } = default!;
        public WhatsAppSetting WhatsApp { get; set; } = default!;
        public PaystackSetting Paystack { get; set; } = default!;
        public ResendSetting Resend { get; set; } = default!;
        public R2Setting R2 { get; set; } = default!;
    }
}