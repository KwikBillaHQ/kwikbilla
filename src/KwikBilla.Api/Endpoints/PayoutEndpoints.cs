using KwikBilla.Api.Extensions;
using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Payouts.GetBanks;
using KwikBilla.Application.Payouts.ResolveAccount;
using KwikBilla.Domain.Common.Enums;
using Microsoft.AspNetCore.Mvc;

namespace KwikBilla.Api.Endpoints
{
    public static class PayoutEndpoints
    {
        public static IEndpointRouteBuilder MapPayoutV1(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/payouts")
                .WithTags("Payouts")
                .MapToApiVersion(1)
                .RequireAccessToken(AccessTokenType.Onboarding, AccessTokenType.PayoutUpdate);

            group.MapGet("/banks", async ([FromServices] IHandler<GetBanksQuery, ApiResponse<List<BankDto>>> handler, 
                    CancellationToken ct) 
                => TypedResults.Ok(await handler.Handle(new GetBanksQuery(), ct)));

            group.MapPost("/resolve-account", async (ResolveAccountQuery query,
                    [FromServices] IHandler<ResolveAccountQuery, ApiResponse<ResolvedAccount>> handler, 
                    CancellationToken ct) 
                => TypedResults.Ok(await handler.Handle(query, ct)));

            return app;
        }
    }
}
