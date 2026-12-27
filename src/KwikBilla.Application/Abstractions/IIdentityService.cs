using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Application.Abstractions
{
    public interface IIdentityService
    {
        Task<string> GetUserName(string userName);
        Task RegisterAsync(string email, string phoneNumber, string password, string firstName, string lastName, SystemRole role, bool forNew = true);
        Task<bool> UserExistsAsync(string email);
    }
}