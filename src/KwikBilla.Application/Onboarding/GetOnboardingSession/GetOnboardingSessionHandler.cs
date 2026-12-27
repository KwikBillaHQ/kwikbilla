using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Onboarding.GetOnboardingSession
{
    public class GetOnboardingSessionHandler(IAppDbContext db) :
        IHandler<GetOnboardingSessionQuery, ApiResponse<OnboardingSessionDto>>
    {
        public async Task<ApiResponse<OnboardingSessionDto>> Handle(GetOnboardingSessionQuery request, CancellationToken ct)
        {
            var session = await db.OnboardingSessions.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == request.SessionId, ct) 
                    ?? throw new NotFoundException("Session not found");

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