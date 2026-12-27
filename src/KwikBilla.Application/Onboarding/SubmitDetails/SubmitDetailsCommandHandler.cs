using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Helpers;
using KwikBilla.Application.Common.Models.Email;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Onboarding.GetOnboardingSession;
using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Onboarding.SubmitDetails
{
    public class SubmitDetailsCommandHandler(IAppDbContext db, 
        IPaystackClient paystack, 
        ICryptoService crypto, 
        IEmailQueue emails) : IHandler<SubmitDetailsCommand, ApiResponse<OnboardingSessionDto>>
    {
        private const int EXPIRATION_MINUTES = 10;

        public async Task<ApiResponse<OnboardingSessionDto>> Handle(
            SubmitDetailsCommand command, CancellationToken ct)
        {
            var session = await db.OnboardingSessions
                .FirstOrDefaultAsync(s => s.Id == command.SessionId, 
                    ct) ?? throw new NotFoundException("Session not found");

            if (session.CurrentStep is not (OnboardingStep.PendingVerification
                                            or OnboardingStep.Complete))
                throw new ConflictException("This step isn't available");

            var verification = await db.EmailVerifications
                .FirstOrDefaultAsync(v => v.ConversationId == command.SessionId, ct);

            if (verification?.ExpiresAt > DateTime.UtcNow.AddMinutes(EXPIRATION_MINUTES - 1))
                throw new ConflictException("Wait a minute before requesting another code");

            var account = await paystack.ResolveAccountAsync(new Common.Models.Paystack.PaystackAccountQuery
            {
                AccountNumber = command.AccountNumber,
                BankCode = command.BankCode,
            }, ct);

            if (!account.Success)
                throw new DomainException("Could not verify that account");

            if(verification is null)
            {
                verification = EmailVerification.For(session.ConversationId);
                db.EmailVerifications.Add(verification);
            }

            var code = crypto.Generate(true);
            verification.Update(command.Email, crypto.Hash(code), EXPIRATION_MINUTES);

            session.SavePending(command.FirstName, 
                command.LastName, 
                command.BusinessName,
                command.Email, 
                command.BankCode, 
                command.AccountNumber, 
                account.Data!.Name);

            await emails.Enqueue(EmailQueueContent.Create(command.Email,
                EmailTemplates.VerificationCode(command.FirstName, code, EXPIRATION_MINUTES)));
            
            await db.SaveChangesAsync(ct);

            var details = session.Email is null ?
                null :
                new SavedDetails(session.FirstName!,
                    session.LastName!,
                    session.BusinessName!,
                    session.Email,
                    session.BankCode!,
                    session.AccountNumber!,
                    session.AccountName!);

            return ApiResponse.Ok(new OnboardingSessionDto(session.CurrentStep, details));
        }
    }
}