using KwikBilla.Application.Common.Helpers;

namespace KwikBilla.Application.Common.Models.Email
{
    public class EmailQueueContent
    {
        public string To { get; set; } = null!;
        public string Subject { get; set; } = null!;
        public string TemplateName { get; set; } = null!;
        public object TemplateModel { get; set; } = null!;
        public List<Attachment> Attachments { get; set; } = [];

        public static EmailQueueContent Create(string to, 
            EmailContent content, 
            List<Attachment>? attachments = null)
        {
            return new EmailQueueContent
            {
                To = to,
                Subject = content.Subject,
                TemplateName = EmailTemplates.Layout,
                TemplateModel = new
                {
                    email_content = content.Html,
                },
                Attachments = attachments ?? []
            };
        }
    }
}