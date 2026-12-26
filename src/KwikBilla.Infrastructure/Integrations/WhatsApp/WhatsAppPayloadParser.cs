using KwikBilla.Application.Messaging.Incoming;
using KwikBilla.Application.Messaging.Payloads.WhatsApp;
using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Infrastructure.Integrations.WhatsApp
{
    public static class WhatsAppPayloadParser
    {
        public static IncomingMessage? Parse(this WhatsAppMessage message)
        {
            if (message == null)
                return null;

            var from = message.From;
            switch (message.Type)
            {
                case "text":
                    return MapMessage(from, message.Text?.Body, IncomingMessageType.Text);
                case "interactive":
                    var menuId = message.Interactive?.List_Reply?.Id ??
                        message.Interactive?.Button_Reply?.Id;

                    if (menuId == null)
                        return null;

                    return MapMessage(from, menuId, IncomingMessageType.Interactive);
                case "document":
                case "image":
                    var id = message.Image?.Id ??
                        message.Document?.Id;
                    var mimeType = message.Image?.Mime_Type ??
                        message.Document?.Mime_Type;
                    var url = message.Image?.Url ??
                        message.Document?.Url;
                    return MapMessage(from, id, mimeType, url, IncomingMessageType.Document);
                case "audio":
                    var audioId = message.Audio?.Id;
                    var type = message.Audio?.Mime_Type;
                    var audioUrl = message.Audio?.Url;
                    var isVoice = message.Audio?.Voice;
                    return MapMessage(from, audioId, type, audioUrl, IncomingMessageType.Audio, isVoice);
                case "button":
                    var payload = message.Button?.Payload;
                    return MapMessage(from, payload, IncomingMessageType.Button);
                default:
                    return null;
            }
        }

        public static WhatsAppMessage? GetMessage(this WhatsAppWebhook webhook)
        {
            return webhook?
                .Entry?.FirstOrDefault()?
                .Changes?.FirstOrDefault()?
                .Value?
                .Messages?.FirstOrDefault();
        }

        public static WhatsAppStatus? GetStatus(this WhatsAppWebhook webhook)
        {
            return webhook?
                .Entry?.FirstOrDefault()?
                .Changes?.FirstOrDefault()?
                .Value?
                .Statuses?.FirstOrDefault();
        }

        static IncomingMessage MapMessage(string from, string? data, IncomingMessageType type)
        {
            var message = new IncomingMessage
            {
                From = from,
                Type = type
            };

            switch (type)
            {
                case IncomingMessageType.Text:
                    message.Text = data;
                    break;
                case IncomingMessageType.Interactive:
                    message.MenuId = data;
                    break;
                case IncomingMessageType.Button:
                    message.Text = data;
                    break;
                default:
                    break;
            }

            return message;
        }

        static IncomingMessage MapMessage(string from,
                                            string? id,
                                            string? mimeType,
                                            string? url,
                                            IncomingMessageType type,
                                            bool? isVoice = null)
        {
            return new IncomingMessage
            {
                From = from,
                Type = type,
                DocumentData = new WhatsAppDocumentData
                {
                    Id = id,
                    Mime_Type = mimeType,
                    Url = url,
                    IsVoice = isVoice
                }
            };
        }
    }
}