using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Models.Email;
using KwikBilla.Domain.Entities;
using KwikBilla.Infrastructure.Notifications.Email.Interfaces;

namespace KwikBilla.Infrastructure.Notifications.Email
{
    internal class EmailQueue(IAppDbContext db, ITemplateRenderer renderer) : IEmailQueue
    {
        public async Task Enqueue(EmailQueueContent content)
        {
            var body = await renderer.RenderAsync(content.TemplateName, content.TemplateModel);

            var message = EmailMessage.Create(
                content.To,
                content.Subject,
                body);

            if(content.Attachments != null && content.Attachments.Count > 0)
            {
                message.Attachments.AddRange(content.Attachments.Select(a => 
                    EmailAttachment.Create(message.Id, a.FileName, a.Content)));
            }

            db.EmailMessages.Add(message);
            await db.SaveChangesAsync();
        }
    }
}