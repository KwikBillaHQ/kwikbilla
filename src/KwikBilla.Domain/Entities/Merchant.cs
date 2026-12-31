using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Domain.Entities
{
    public class Merchant : BaseEntity
    {
        public Guid UserId { get; set; }
        public string PublicId { get; set; } = default!;
        public string WhatsAppNumber { get; set; } = default!;
        public string? BusinessName { get; set; }
        public string? LogoUrl { get; set; }
        public CountryCodes CountryCode { get; set; } = CountryCodes.NG;
        public DateTime? OnboardedAt { get; set; }
        public bool IsOnboarded => OnboardedAt is not null;

        public MerchantSettings? Settings { get; set; }
        public PayoutAccount? PayoutAccount { get; set; }

        private Merchant() { }

        public static Merchant Create(Guid userId, string whatsAppNumber, string publicId) => new()
        {
            UserId = userId,
            WhatsAppNumber = whatsAppNumber,
            PublicId = publicId,
            Settings = new MerchantSettings()
        };

        public void CompleteOnboarding(string businessName)
        {
            BusinessName = businessName;
            OnboardedAt = DateTime.UtcNow;
        }

        public void SetLogo(string url) => LogoUrl = url;
    }
}
