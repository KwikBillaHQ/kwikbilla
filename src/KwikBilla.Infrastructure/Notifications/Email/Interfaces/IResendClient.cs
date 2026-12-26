using KwikBilla.Domain.Entities;

namespace KwikBilla.Infrastructure.Notifications.Email.Interfaces
{
    internal interface IResendClient
    {
        Task SendAsync(EmailMessage message, CancellationToken ct = default);
    }
}