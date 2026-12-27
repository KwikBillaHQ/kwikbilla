using KwikBilla.Api.Extensions;
using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Onboarding.CompleteOnboarding;
using KwikBilla.Application.Onboarding.GetOnboardingSession;
using KwikBilla.Application.Onboarding.SubmitDetails;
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

            group.MapGet("/session", async (HttpContext http, 
                [FromServices] IHandler<GetOnboardingSessionQuery, ApiResponse<OnboardingSessionDto>> handler, 
                CancellationToken ct) =>
            {
                var token = (AccessToken)http.Items[nameof(AccessToken)]!;
                return TypedResults.Ok(await handler.Handle(new(token.ReferenceId), ct));
            });

            group.MapPost("/details", async (SubmitDetailsCommand command, 
                HttpContext http, 
                [FromServices] IHandler<SubmitDetailsCommand, ApiResponse<OnboardingSessionDto>> handler,
                CancellationToken ct) =>
            {
                var token = (AccessToken)http.Items[nameof(AccessToken)]!;
                return TypedResults.Ok(await handler.Handle(command with { SessionId = token.ReferenceId }, ct));
            });

            group.MapPost("/complete", async (CompleteOnboardingCommand command, 
                HttpContext http,
                [FromServices] IHandler<CompleteOnboardingCommand, ApiResponse<OnboardingResult>> handler,
                CancellationToken ct) =>
            {
                var token = (AccessToken)http.Items[nameof(AccessToken)]!;
                return TypedResults.Ok(await handler.Handle(command with { SessionId = token.ReferenceId }, ct));
            });

            return app;
        }
    }
}