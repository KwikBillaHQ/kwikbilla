namespace KwikBilla.Application.Settings
{
    public class AdminSetting
    {
        public const string SectionName = "Admin";
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string ClientBaseUrl { get; set; } = default!;
    }
}