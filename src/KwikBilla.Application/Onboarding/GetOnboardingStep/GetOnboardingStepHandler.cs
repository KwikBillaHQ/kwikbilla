using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Onboarding.GetOnboardingStep
{
    public class GetOnboardingStepHandler(IAppDbContext db) :
        IHandler<GetOnboardingStepQuery, ApiResponse<OnboardingStepDto>>
    {
        public async Task<ApiResponse<OnboardingStepDto>> Handle(GetOnboardingStepQuery request, CancellationToken ct)
        {
            var session = await db.OnboardingSessions.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == request.SessionId, ct) 
                    ?? throw new NotFoundException("Session not found");

            return ApiResponse.Ok(new OnboardingStepDto(session.CurrentStep.ToString()));
        }
    }
}