namespace KwikBilla.Api.Endpoints.V1
{
    public static class PingEndpointsV1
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
    }
}
