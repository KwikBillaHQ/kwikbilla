using KwikBilla.Application.Common.Models.Email;

namespace KwikBilla.Application.Abstractions
{
    public interface IEmailQueue
    {
        Task Enqueue(EmailQueueContent content);
    }
}