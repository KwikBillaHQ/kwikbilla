using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Domain.Entities
{
    public class MerchantSettings : BaseEntity
    {
        public Guid MerchantId { get; set; }
        public bool RemindersEnabled { get; set; } = true;
        public Currencies Currency { get; set; } = Currencies.NGN;
    }
}