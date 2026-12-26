namespace KwikBilla.Api.Endpoints.V2
{
    public static class PingEndpointsV2
    {
        public static IEndpointRouteBuilder MapPingV2(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/ping")
                .WithTags("Ping")
                .MapToApiVersion(2);

            group.MapGet("/", () => Results.Ok(new
            {
                message = "pong",
                version = "v2",
                serverTime = DateTime.UtcNow
            }));

            return app;
        }
    }
}
