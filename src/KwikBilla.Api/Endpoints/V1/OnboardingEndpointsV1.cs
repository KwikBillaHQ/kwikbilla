using KwikBilla.Api.Extensions;
using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Onboarding.GetOnboardingStep;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace KwikBilla.Api.Endpoints.V1
{
    public static class OnboardingEndpointsV1
    {
        public static IEndpointRouteBuilder MapOnboardingEndpointV1(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/onboarding")
                .WithTags("Onboarding")
                .MapToApiVersion(1)
                .RequireAccessToken(AccessTokenType.Onboarding);

            group.MapGet("/step", async (HttpContext http, 
                [FromServices] IHandler<GetOnboardingStepQuery, ApiResponse<OnboardingStepDto>> handler, 
                CancellationToken ct) =>
            {
                var token = (AccessToken)http.Items[nameof(AccessToken)]!;
                return TypedResults.Ok(await handler.Handle(new(token.ReferenceId), ct));
            });

            return app;
        }
    }
}
