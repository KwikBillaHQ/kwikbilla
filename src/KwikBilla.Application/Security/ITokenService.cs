using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Application.Security
{
    public interface ITokenService
    {
        Task<string> IssueAsync(AccessTokenType type, 
            Guid referenceId, 
            TimeSpan lifetime, 
            bool shortCode, 
            CancellationToken ct = default);
    }
}