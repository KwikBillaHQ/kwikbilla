namespace KwikBilla.Api.Endpoints
{
    public static class PingEndpoints
    {
        public static IEndpointRouteBuilder MapPingV1(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/ping")
                .WithTags("Ping")
                .MapToApiVersion(1);

            group.MapGet("/", () => Results.Ok(new 
            { 
                message = "pong", 
                version = "v1" 
            }));

            return app;
        }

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
