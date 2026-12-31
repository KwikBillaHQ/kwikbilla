using KwikBilla.Application.Messaging.Outgoing.WhatsApp.Payloads;

namespace KwikBilla.Application.Messaging.Outgoing.WhatsApp
{
    public class WhatsAppTemplateRequest(string recipient, string templateName, string language = "en")
    {
        public string Messaging_product { get; set; } = "whatsapp";
        public string To { get; set; } = recipient;
        public string Type { get; set; } = "template";
        public TemplateRequest Template { get; set; } = new()
        {
            Name = templateName,
            Language = new TemplateLanguage { Code = language }
        };

        /// <summary>
        /// Initialize the body for the template
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public WhatsAppTemplateRequest WithBody(params string[] values)
        {
            Template.Components.Add(new TemplateComponent
            {
                Type = "body",
                Parameters = [.. values.Select(v => new TemplateParameter { Type = "text", Text = v })]
            });
            return this;
        }

        /// <summary>
        /// Adding reply button to the template
        /// </summary>
        /// <param name="payload"></param>
        /// <returns></returns>
        public WhatsAppTemplateRequest WithQuickReply(string payload)
        {
            var index = Template.Components.Count(c => c.Type == "button");

            Template.Components.Add(new TemplateComponent
            {
                Type = "button",
                Sub_type = "quick_reply",
                Index = index.ToString(),
                Parameters = [new TemplateParameter { Type = "payload", Payload = payload }]
            });
            return this;
        }

        /// <summary>
        /// Adding document to the template. Should come before WithBody
        /// </summary>
        /// <param name="mediaId"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public WhatsAppTemplateRequest WithDocument(string mediaId, string fileName)
        {
            Template.Components.Add(new TemplateComponent
            {
                Type = "header",
                Parameters = [new TemplateParameter { Type = "document", Document = new(mediaId, fileName) }]
            });
            return this;
        }

        /// <summary>
        /// Adds CTA button to the template
        /// </summary>
        /// <param name="suffix"></param>
        /// <returns></returns>
        public WhatsAppTemplateRequest WithCTAButton(string suffix)
        {
            var index = Template.Components.Count(c => c.Type == "button");
            Template.Components.Add(new TemplateComponent
            {
                Type = "button",
                Sub_type = "url",
                Index = index.ToString(),
                Parameters = [new TemplateParameter { Type = "text", Text = suffix }]
            });
            return this;
        }
    }
}