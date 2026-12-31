using KwikBilla.Api.Extensions;
using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Orders.AcceptOrder;
using KwikBilla.Application.Orders.GetOrderReview;
using KwikBilla.Application.Orders.OrderActions;
using KwikBilla.Domain.Common.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Api.Endpoints
{
    public static class OrderReviewEndpoints
    {
        public static IEndpointRouteBuilder MapOrderReviewV1(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/review-order").WithTags("Order review")
                .MapToApiVersion(1)
                .RequireAccessToken(AccessTokenType.OrderReview);

            group.MapGet("/", async (HttpContext http,
                [FromServices] IHandler<GetOrderReviewQuery, ApiResponse<OrderReviewDto>> handler,
                CancellationToken ct) =>
                TypedResults.Ok(await handler.Handle(new(http.OrderId()), ct)));

            group.MapPost("/accept", async (AcceptOrderCommand command, HttpContext http,
                [FromServices] IHandler<AcceptOrderCommand, ApiResponse<bool>> handler,
                CancellationToken ct) =>
                TypedResults.Ok(await handler.Handle(command with { OrderId = http.OrderId() }, ct)));

            group.MapPost("/reject", async (HttpContext http, IAppDbContext db,
                [FromServices] IHandler<OrderActionCommand, ApiResponse<bool>> handler,
                CancellationToken ct) =>
            {
                var orderId = http.OrderId();
                var order = await db.Orders.Where(o => o.Id == orderId)
                    .Join(db.Merchants, o => o.MerchantId, m => m.Id,
                        (o, m) => new { o.PublicId, m.WhatsAppNumber })
                    .FirstAsync(ct);

                return TypedResults.Ok(await handler.Handle(
                    new(order.WhatsAppNumber, order.PublicId, OrderAction.Reject), ct));
            });

            return app;
        }
    }
}