using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace KwikBilla.Api.Endpoints.V1
{
    public static class WhatsAppWebhookV1
    {
        public static IEndpointRouteBuilder MapWhatsAppWebhookV1(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/webhooks/whatsapp")
                .WithTags("WhatsApp")
                .MapToApiVersion(1)
                .ExcludeFromDescription();

            group.MapGet("/", (
                [FromQuery(Name = "hub.mode")] string? mode,
                [FromQuery(Name = "hub.verify_token")] string? token,
                [FromQuery(Name = "hub.challenge")] string? challenge,
                IOptions<AppSettings> options) =>
                    mode == "subscribe" && token == options.Value.WhatsApp.VerifyToken
                        ? Results.Text(challenge ?? "")
                        : Results.StatusCode(403));

            group.MapPost("/", Receive);

            return app;
        }

        private static async Task<IResult> Receive(
            HttpRequest request,
            IOptions<AppSettings> options,
            IWebhookInbox inbox, 
            CancellationToken ct)
        {
            using var buffer = new MemoryStream();
            await request.Body.CopyToAsync(buffer, ct);
            var body = buffer.ToArray();

            var secret = Encoding.UTF8.GetBytes(options.Value.WhatsApp.AppSecret);
            var expected = "sha256=" + Convert.ToHexString(HMACSHA256.HashData(secret, body)).ToLowerInvariant();
            var actual = request.Headers["X-Hub-Signature-256"].ToString();

            if (!CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(actual)))
                return Results.Unauthorized();

            await inbox.SaveAsync(Encoding.UTF8.GetString(body), WebhookSource.WhatsApp, ct);
            return Results.Ok();
        }
    }
}