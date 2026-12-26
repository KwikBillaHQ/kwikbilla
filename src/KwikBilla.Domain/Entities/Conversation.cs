using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Domain.Entities
{
    public class Conversation : BaseEntity
    {
        public string PhoneNumber { get; private set; } = null!;
        public ConversationType Type { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public DateTime? EndedAt { get; private set; }

        public bool IsExpired => ExpiresAt <= DateTime.UtcNow;

        private Conversation() { }

        public static Conversation Start(string phone, ConversationType type)
        {
            var c = new Conversation { PhoneNumber = phone, Type = type };
            c.Touch();
            return c;
        }

        public void Touch() => ExpiresAt = DateTime.UtcNow.AddMinutes(GetMinutes());
        public void End() => EndedAt = DateTime.UtcNow;

        double GetMinutes()
        {
            return Type switch
            {
                ConversationType.Menu => 0.5,
                ConversationType.Onboarding => 20,
                ConversationType.Order => 20,
                ConversationType.Invoice => 20,
                _ => throw new NotImplementedException()
            };
        }
    }
}
