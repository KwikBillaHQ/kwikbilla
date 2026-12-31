using KwikBilla.Api.Extensions;
using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common.Enums;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace KwikBilla.Api.Endpoints
{
    public static class PaystackEndpoints
    {
        public static IEndpointRouteBuilder MapPaystackWebhookV1(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/webhooks/paystack")
                .WithTags("Paystack")
                .MapToApiVersion(1)
                .ExcludeFromDescription();

            group.MapPost("/", Receive);

            return app;
        }

        private static async Task<IResult> Receive(
            HttpRequest request,
            IOptions<AppSettings> options,
            IWebhookInbox inbox,
            CancellationToken ct)
        {
            var body = await request.ReadBody();
            var signature = request.Headers["x-paystack-signature"].ToString();

            var key = Encoding.UTF8.GetBytes(options.Value.Paystack.PrivateKey);
            var computed = Convert.ToHexString(
                HMACSHA512.HashData(key, Encoding.UTF8.GetBytes(body))).ToLowerInvariant();

            if (!CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(computed), Encoding.UTF8.GetBytes(signature)))
                return Results.Unauthorized();

            await inbox.SaveAsync(body, WebhookSource.Paystack, ct);
            return Results.Ok();
        }
    }
}