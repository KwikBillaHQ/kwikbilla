namespace KwikBilla.Application.Settings
{
    public class JwtSetting
    {
        public const string SectionName = "Jwt";
        public string Issuer { get; init; } = null!;
        public string Audience { get; init; } = null!;
        public string Secret { get; init; } = null!;
        public int Expires { get; init; }
    }
}