using KwikBilla.Domain.Common;

namespace KwikBilla.Domain.Entities
{
    public class MerchantSecurity : BaseEntity
    {
        public Guid MerchantId { get; private set; }
        public string PinHash { get; private set; } = null!;
        public int FailedAttempts { get; private set; }
        public DateTime? LockedUntil { get; private set; }

        public bool IsLocked => LockedUntil > DateTime.UtcNow;

        private MerchantSecurity() { }

        public static MerchantSecurity Create(Guid merchantId, string pinHash) => new()
        {
            MerchantId = merchantId,
            PinHash = pinHash
        };

        public void RecordFailedAttempt()
        {
            if (++FailedAttempts >= 5)
            {
                LockedUntil = DateTime.UtcNow.AddMinutes(30);
                FailedAttempts = 0;
            }
        }

        public void ResetAttempts()
        {
            FailedAttempts = 0;
            LockedUntil = null;
        }
    }
}