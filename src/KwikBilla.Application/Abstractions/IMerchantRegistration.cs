using KwikBilla.Application.Common.Models;

namespace KwikBilla.Application.Abstractions
{
    public interface IMerchantRegistration
    {
        Task<RegisteredMerchant> RegisterAsync(Guid sessionId, string pin, CancellationToken ct);
    }
}