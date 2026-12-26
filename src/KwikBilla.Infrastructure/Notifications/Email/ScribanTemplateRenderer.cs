using KwikBilla.Application.Settings;
using KwikBilla.Infrastructure.Notifications.Email.Interfaces;
using Microsoft.Extensions.Options;
using Scriban;
using Scriban.Runtime;
using System.Reflection;

namespace KwikBilla.Infrastructure.Notifications.Email
{
    internal class ScribanTemplateRenderer(IOptions<AppSettings> options) : ITemplateRenderer
    {
        private readonly ResendSetting _setting = options.Value.Resend;
        private readonly Assembly _assembly = typeof(ScribanTemplateRenderer).Assembly;

        public async Task<string> RenderAsync(string templateName, object model)
        {
            var resourceName = $"KwikBilla.Infrastructure.Notifications.Email.Templates.{templateName}.html";
            await using var stream = _assembly.GetManifestResourceStream(resourceName) ??
                throw new FileNotFoundException($"Template '{templateName}' not found");

            using var reader = new StreamReader(stream);
            var rawTemplate = await reader.ReadToEndAsync();

            var scriptObject = new ScriptObject();
            scriptObject.Import(model, renamer: member => member.Name);
            scriptObject.Add("current_year", DateTime.UtcNow.Year);
            scriptObject.Add("platform_name", _setting.PlatformName);
            scriptObject.Add("support_email", _setting.SupportEmail);

            var context = new TemplateContext();
            context.PushGlobal(scriptObject);

            var template = Template.Parse(rawTemplate);
            return await template.RenderAsync(context);
        }
    }
}
