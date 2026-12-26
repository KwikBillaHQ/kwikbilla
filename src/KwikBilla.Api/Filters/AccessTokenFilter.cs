using KwikBilla.Application.Abstractions;
using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Api.Filters
{
    public class AccessTokenFilter(IAppDbContext db, 
        ICryptoService crypto, 
        AccessTokenType[] allowed) : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(
            EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var http = context.HttpContext;
            var raw = http.Request.Headers["X-Access-Token"].ToString();

            if (string.IsNullOrWhiteSpace(raw))
                throw new UnauthorizedException("Invalid or expired link");

            var hash = crypto.Hash(raw);
            var token = await db.AccessTokens
                .FirstOrDefaultAsync(t => t.TokenHash == hash, http.RequestAborted);

            if (token is not { IsValid: true } || !allowed.Contains(token.Type))
                throw new UnauthorizedException("Invalid or expired link");

            http.Items[nameof(AccessToken)] = token;
            return await next(context);
        }
    }
}
