using KwikBilla.Application.Abstractions;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Security
{
    internal class TokenService(IAppDbContext db, 
        ICryptoService crypto) : ITokenService
    {
        public async Task<string> IssueAsync(AccessTokenType type, 
            Guid referenceId, 
            TimeSpan lifetime,
            bool shortCode,
            CancellationToken ct = default)
        {
            var existing = await db.AccessTokens
            .Where(t => t.ReferenceId == referenceId
                     && t.Type == type && t.UsedAt == null)
            .ToListAsync(ct);

            existing.ForEach(t => t.MarkUsed());

            var raw = crypto.Generate(shortCode);

            db.AccessTokens.Add(AccessToken.Create(crypto.Hash(raw), 
                type, referenceId, 
                lifetime));

            await db.SaveChangesAsync(ct);

            return raw;
        }
    }
}