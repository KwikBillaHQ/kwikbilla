using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Orders;
using KwikBilla.Application.Orders.GetReceipt;
using Microsoft.AspNetCore.Mvc;

namespace KwikBilla.Api.Endpoints
{
    public static class ReceiptEndpoints
    {
        public static IEndpointRouteBuilder MapReceiptV1(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/receipts/{invoicePublicId}")
                .WithTags("Receipt")
                .MapToApiVersion(1);

            group.MapGet("/", async (string invoicePublicId,
                    [FromServices] IHandler<GetReceiptQuery, ApiResponse<ReceiptDto>> handler,
                    CancellationToken ct, int page = 1, string? search = null) =>
                    TypedResults.Ok(await handler.Handle(new(invoicePublicId), ct)))
                .RequireRateLimiting("store-read");

            return app;
        }
    }
}