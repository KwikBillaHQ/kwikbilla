using KwikBilla.Api.Extensions;
using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Dashboards.Overview;
using KwikBilla.Application.Dashboards.Overview.GetDashboardOverview;
using KwikBilla.Domain.Common.Enums;
using Microsoft.AspNetCore.Mvc;

namespace KwikBilla.Api.Endpoints
{
    public static class DashboardEndpoints
    {
        public static IEndpointRouteBuilder MapDashboardV1(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/dashboard")
                .WithTags("Dashboards")
                .MapToApiVersion(1)
                .RequireAccessToken(AccessTokenType.Store);

            group.MapGet("/overview", async (HttpContext http,
                [FromServices] IHandler<GetDashboardOverviewQuery, ApiResponse<OverviewDashboard>> handler, 
                CancellationToken ct, 
                int days = 30) => 
                    TypedResults.Ok(await handler.Handle(new(http.MerchantId(), days), ct)));

            return app;
        }
    }
}