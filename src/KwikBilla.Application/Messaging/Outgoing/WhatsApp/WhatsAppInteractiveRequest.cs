using KwikBilla.Application.Messaging.Outgoing.WhatsApp.Payloads;

namespace KwikBilla.Application.Messaging.Outgoing.WhatsApp
{
    public class WhatsAppInteractiveRequest(string recipient)
    {
        public string Messaging_product { get; set; } = "whatsapp";
        public string To { get; set; } = recipient;
        public string Type { get; set; } = "interactive";
        public WhatsAppTextRequest Text { get; set; } = default!;
        public WhatsAppImageRequest Image { get; set; } = default!;
        public InteractiveMessageRequest Interactive { get; set; } = default!;

        /// <summary>
        /// Initialize Interactive object
        /// </summary>
        /// <param name="bodyText"></param>
        /// <returns></returns>
        public WhatsAppInteractiveRequest WithInteraction(string bodyText)
        {
            Interactive = new InteractiveMessageRequest
            {
                Body = new InteractiveBodyRequest
                {
                    Text = bodyText
                },
                Footer = new() { Text = "Powered by KwikBilla" }
            };

            return this;
        }

        /// <summary>
        /// Build CTA button request
        /// </summary>
        /// <param name="url"></param>
        /// <param name="buttonText"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public WhatsAppInteractiveRequest WithCTA(string url, string buttonText)
        {
            if (Interactive == null) throw new InvalidOperationException(nameof(Interactive));

            Interactive.Type = "cta_url";
            Interactive.Action = new InteractiveActionRequest
            {
                Name = "cta_url",
                Parameters = new InteractiveActionParametersRequest
                {
                    Display_text = buttonText,
                    Url = url
                }
            };

            return this;
        }

        /// <summary>
        /// Build list options. 
        /// </summary>
        /// <param name="title"></param>
        /// <param name="buttonText"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public WhatsAppInteractiveRequest WithListOptions(string title, string buttonText, List<WhatsAppOption> options)
        {
            if (Interactive == null) throw new InvalidOperationException(nameof(Interactive));

            Interactive.Type = "list";
            Interactive.Action = new InteractiveActionRequest
            {
                Button = buttonText,
                Sections = new List<InteractiveActionSectionRequest>
                {
                    new InteractiveActionSectionRequest
                    {
                        Title = title,
                        Rows = [.. options.Select(s => new SectionRowRequest
                        {
                            Id = s.Id,
                            Title = s.Name
                        })]
                    }
                }
            };

            return this;
        }

        /// <summary>
        /// Build button options
        /// </summary>
        /// <param name="options"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public WhatsAppInteractiveRequest WithButtonOptions(List<WhatsAppOption> options)
        {
            if (Interactive == null) throw new InvalidOperationException(nameof(Interactive));

            Interactive.Type = "button";
            Interactive.Action = new InteractiveActionRequest
            {
                Buttons = [.. options.Select(b => new InteractiveActionButtonRequest
                {
                    Type = "reply",
                    Reply = new InteractionActionButtonReplyRequest
                    {
                        Id = b.Id,
                        Title = b.Name
                    }
                })]
            };

            return this;
        }

        /// <summary>
        /// Plain text builder
        /// </summary>
        /// <param name="bodyText"></param>
        /// <returns></returns>
        public WhatsAppInteractiveRequest WithText(string bodyText)
        {
            Type = "text";
            Text = new WhatsAppTextRequest
            {
                Body = bodyText
            };

            return this;
        }

        /// <summary>
        /// Build image with caption request
        /// </summary>
        /// <param name="mediaId"></param>
        /// <param name="caption"></param>
        /// <returns></returns>
        public WhatsAppInteractiveRequest WithImage(string mediaId, string caption)
        {
            Type = "image";
            Image = new WhatsAppImageRequest
            {
                Id = mediaId,
                Caption = caption
            };

            return this;
        }

        /// <summary>
        /// Inserts a document header to the message
        /// </summary>
        /// <param name="mediaId"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public WhatsAppInteractiveRequest WithDocumentHeader(string mediaId, string fileName)
        {
            if (Interactive == null)
                throw new InvalidOperationException("Call WithInteraction first");

            Interactive.Header = new() { Type = "document", Document = new(mediaId, fileName) };
            return this;
        }

        /// <summary>
        /// Inserts a text header to the message
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public WhatsAppInteractiveRequest WithTextHeader(string text)
        {
            if (Interactive == null)
                throw new InvalidOperationException("Call WithInteraction first");

            Interactive.Header = new() { Type = "text", Text = text };
            return this;
        }
    }
}