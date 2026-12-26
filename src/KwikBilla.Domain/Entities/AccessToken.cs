using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Domain.Entities
{
    public class AccessToken : BaseEntity
    {
        public string TokenHash { get; private set; } = null!;
        public AccessTokenType Type { get; private set; }
        public Guid ReferenceId { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public DateTime? UsedAt { get; private set; }

        public bool IsValid => UsedAt is null && ExpiresAt > DateTime.UtcNow;
        public void MarkUsed() => UsedAt = DateTime.UtcNow;

        private AccessToken() { }

        public static AccessToken Create(string hash, 
            AccessTokenType type, 
            Guid referenceId, 
            TimeSpan lifetime) => new()
        {
            TokenHash = hash,
            Type = type,
            ReferenceId = referenceId,
            ExpiresAt = DateTime.UtcNow.Add(lifetime)
        };
    }
}
