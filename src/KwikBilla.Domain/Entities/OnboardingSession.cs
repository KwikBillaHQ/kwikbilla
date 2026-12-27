using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Domain.Entities
{
    public class OnboardingSession : BaseEntity
    {
        public Guid ConversationId { get; private set; }
        public OnboardingStep CurrentStep { get; private set; }
        public DateTime? CompletedAt { get; private set; }
        // Post-start props
        public string? FirstName { get; private set; }
        public string? LastName { get; private set; }
        public string? BusinessName { get; private set; }
        public string? Email { get; private set; }
        public string? BankCode { get; private set; }
        public string? AccountNumber { get; private set; }
        public string? AccountName { get; private set; }

        private OnboardingSession() { }

        public static OnboardingSession For(Guid conversationId) =>
            new() { ConversationId = conversationId, CurrentStep = OnboardingStep.Start };

        public void SavePending(string firstName, string lastName, 
            string businessName, string email, 
            string bankCode, string accountNumber, 
            string accountName)
        {
            FirstName = firstName;
            LastName = lastName;
            BusinessName = businessName;
            Email = email;
            BankCode = bankCode;
            AccountNumber = accountNumber;
            AccountName = accountName;
            MoveTo(OnboardingStep.Complete);
        }

        public void MoveTo(OnboardingStep step)
        {
            CurrentStep = step;
        }

        public void Complete() => CompletedAt = DateTime.UtcNow;
    }
}