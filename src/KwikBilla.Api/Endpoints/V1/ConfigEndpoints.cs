using KwikBilla.Application.Common.Models;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Settings;
using Microsoft.Extensions.Options;

namespace KwikBilla.Api.Endpoints.V1
{
    public static class ConfigEndpoints
    {
        public static IEndpointRouteBuilder MapConfigV1(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/config")
                .WithTags("Config")
                .MapToApiVersion(1);

            group.MapGet("/", (IOptions<AppSettings> options) =>
                Results.Ok(ApiResponse.Ok(new ClientConfig(options.Value.WhatsApp.PublicNumber))));

            return app;
        }
    }
}
