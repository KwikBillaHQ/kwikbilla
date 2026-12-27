namespace KwikBilla.Application.Settings
{
    public class R2Setting
    {
        public const string SectionName = "R2";
        public string AccountId { get; set; } = "";
        public string AccessKey { get; set; } = "";
        public string SecretKey { get; set; } = "";
        public string Bucket { get; set; } = "";
        public string PublicBaseUrl { get; set; } = "";
        public int Ttl { get; set; }
    }
}