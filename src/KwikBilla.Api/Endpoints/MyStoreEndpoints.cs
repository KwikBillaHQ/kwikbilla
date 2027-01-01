using KwikBilla.Api.Extensions;
using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Orders;
using KwikBilla.Application.Orders.FulfillOrder;
using KwikBilla.Application.Orders.GetOrdersByStatus;
using KwikBilla.Application.Orders.ReviewOrder;
using KwikBilla.Domain.Common.Enums;
using Microsoft.AspNetCore.Mvc;

namespace KwikBilla.Api.Endpoints
{
    public static class MyStoreEndpoints
    {
        public static IEndpointRouteBuilder MapMyStoreV1(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/my-store")
                .WithTags("My store")
                .MapToApiVersion(1)
                .RequireAccessToken(AccessTokenType.Store);

            group.MapGet("/orders", async (HttpContext http,
                [FromServices] IHandler<GetOrdersByStatusQuery, PagedResult<OrderDto>> handler,
                CancellationToken ct,
                int page = 1,
                OrderStatus status = OrderStatus.AwaitingConfirmation) =>
                    TypedResults.Ok(await handler
                        .Handle(new(http.MerchantId(), page, status), ct)));

            group.MapPost("/orders/{id:guid}/fulfil", async (Guid id,
                HttpContext http,
                IHandler<FulfillOrderCommand, ApiResponse<bool>> handler, 
                CancellationToken ct) =>
                    TypedResults.Ok(await handler.Handle(new(id, http.MerchantId()), ct)));

            group.MapPost("/orders/{id:guid}/review", async (Guid id,
                HttpContext http,
                IHandler<ReviewOrderCommand, ApiResponse<string>> handler,
                CancellationToken ct) =>
                    TypedResults.Ok(await handler.Handle(new(id, http.MerchantId()), ct)));

            return app;
        }
    }
}