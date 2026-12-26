namespace KwikBilla.Infrastructure.Notifications.Email.Interfaces
{
    internal interface ITemplateRenderer
    {
        Task<string> RenderAsync(string templateName, object model);
    }
}