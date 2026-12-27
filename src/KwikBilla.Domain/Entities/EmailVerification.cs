using KwikBilla.Domain.Common;

namespace KwikBilla.Domain.Entities
{
    public class EmailVerification : BaseEntity
    {
        public Guid ConversationId { get; private set; }
        public string Email { get; private set; } = null!;
        public string CodeHash { get; private set; } = null!;
        public DateTime ExpiresAt { get; private set; }
        public int Attempts { get; private set; }
        public DateTime? VerifiedAt { get; private set; }

        public static EmailVerification For(Guid conversationId) =>
            new() { ConversationId = conversationId };

        public void Update(string email, 
            string hash, 
            int expires = 10, 
            int attempts = 0, 
            DateTime? verifiedAt = null)
        {
            Email = email;
            CodeHash = hash;
            ExpiresAt = DateTime.UtcNow.AddMinutes(expires);
            Attempts = attempts;
            VerifiedAt = verifiedAt;
        }

        public void Attempt() => Attempts++;

        public void Verify() => VerifiedAt = DateTime.UtcNow;
    }
}