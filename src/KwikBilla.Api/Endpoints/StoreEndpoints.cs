using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Orders;
using KwikBilla.Application.Orders.Checkout;
using KwikBilla.Application.Orders.GetOrderItems;
using Microsoft.AspNetCore.Mvc;

namespace KwikBilla.Api.Endpoints
{
    public static class StoreEndpoints
    {
        public static IEndpointRouteBuilder MapStoreV1(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/store/{storeId}")
                .WithTags("Store")
                .MapToApiVersion(1);

            group.MapGet("/", async (string storeId,
                    [FromServices] IHandler<GetStoreQuery, ApiResponse<StorePageDto>> handler,
                    CancellationToken ct, int page = 1, string? search = null) =>
                    TypedResults.Ok(await handler.Handle(new(storeId.ToUpperInvariant(), page, search), ct)))
                .RequireRateLimiting("store-read");

            group.MapPost("/checkout", async (string storeId, CheckoutCommand command,
                    [FromServices] IHandler<CheckoutCommand, ApiResponse<CheckoutResult>> handler,
                    CancellationToken ct) =>
                    TypedResults.Ok(await handler.Handle(command with { StoreId = storeId.ToUpperInvariant() }, ct)))
                .RequireRateLimiting("store-write");

            return app;
        }
    }
}