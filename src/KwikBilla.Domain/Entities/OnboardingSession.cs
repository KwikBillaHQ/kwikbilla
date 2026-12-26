using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Domain.Entities
{
    public class OnboardingSession : BaseEntity
    {
        public Guid ConversationId { get; private set; }
        public OnboardingStep CurrentStep { get; private set; }
        public DateTime? CompletedAt { get; private set; }

        private OnboardingSession() { }

        public static OnboardingSession For(Guid conversationId) =>
            new() { ConversationId = conversationId, CurrentStep = OnboardingStep.Start };

        public void MoveTo(OnboardingStep step)
        {
            CurrentStep = step;
        }
    }
}