using KwikBilla.Api.Extensions;
using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Business;
using KwikBilla.Application.Business.GetProfile;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Common.Enums;
using Microsoft.AspNetCore.Mvc;

namespace KwikBilla.Api.Endpoints
{
    public static class BusinessEndpoints
    {
        public static IEndpointRouteBuilder MapBusinessV1(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/business").WithTags("Business")
                .MapToApiVersion(1)
                .RequireAccessToken(AccessTokenType.Catalogue, AccessTokenType.Store);

            group.MapGet("/profile", async(HttpContext http,
                [FromServices] IHandler<GetBusinessProfileQuery, ApiResponse<BusinessProfileDto>> handler,
                CancellationToken ct) => 
                    TypedResults.Ok(await handler.Handle(new(http.MerchantId()), ct)));

            return app;
        }
    }
}