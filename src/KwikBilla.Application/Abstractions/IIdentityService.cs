using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Application.Abstractions
{
    public interface IIdentityService
    {
        Task RegisterAsync(string email, string phoneNumber, string password, string firstName, string lastName, SystemRole role, bool forNew = true);
        Task<Guid> RegisterAsync(string phone, CancellationToken ct);
        Task<bool> UserExistsAsync(string email);
    }
}