using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Messaging.Outgoing.WhatsApp;
using KwikBilla.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Onboarding.CompleteOnboarding
{
    public class CompleteOnboardingCommandHandler(IAppDbContext db, 
        ICryptoService crypto, 
        IMerchantRegistration registration, 
        IWhatsAppClient whatsApp) : IHandler<CompleteOnboardingCommand, ApiResponse<OnboardingResult>>
    {
        public async Task<ApiResponse<OnboardingResult>> Handle(CompleteOnboardingCommand command, CancellationToken ct)
        {
            var session = await db.OnboardingSessions
                .FirstOrDefaultAsync(s => s.Id == command.SessionId, ct)
                ?? throw new NotFoundException("Session not found");

            var verification = await db.EmailVerifications
                .FirstOrDefaultAsync(v => v.ConversationId == session.ConversationId, ct)
                    ?? throw new ConflictException("Enter your details first");

            if (verification.ExpiresAt < DateTime.UtcNow || verification.Attempts >= 5)
                throw new DomainException("Code expired. Request a new one.");

            if (verification.CodeHash != crypto.Hash(command.Code))
            {
                verification.Attempt();
                await db.SaveChangesAsync(ct);
                throw new DomainException("Incorrect code");
            }

            verification.Verify();

            var merchant = await registration.RegisterAsync(command.SessionId, command.Pin, ct);

            await whatsApp.SendAsync(new WhatsAppInteractiveRequest(merchant.Phone)
                .WithText($"You're all set! Your merchant ID is `{merchant.PublicId}`."), ct);

            return ApiResponse.Ok(new OnboardingResult(merchant.PublicId));
        }
    }
}