using KwikBilla.Api.Filters;
using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Api.Extensions
{
    public static class AccessTokenFilterExtensions
    {
        public static TBuilder RequireAccessToken<TBuilder>(
            this TBuilder builder, params AccessTokenType[] allowed)
            where TBuilder : IEndpointConventionBuilder =>
            builder.AddEndpointFilter(async (context, next) =>
            {
                var filter = ActivatorUtilities.CreateInstance<AccessTokenFilter>(
                    context.HttpContext.RequestServices, (object)allowed);

                return await filter.InvokeAsync(context, next);
            });
    }
}
