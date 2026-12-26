using KwikBilla.Application.Common.Helpers;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Messaging.Outgoing.WhatsApp.Payloads;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Common.Extensions;

namespace KwikBilla.Application.Messaging.Outgoing.WhatsApp
{
    public static class OutgoingRequestExtensions
    {
        public static WhatsAppInteractiveRequest GetMenuOptionPayload(string phone, string? name)
        {
            var options = Enum.GetValues<MainMenuItems>()
                .Select(s => new WhatsAppOption(s.GetDescription(), StringHelpers.ToMenuName(s)))
                .ToList();

            var payload = new WhatsAppInteractiveRequest(phone)
                .WithInteraction(ResponseMessages.GetMenuGreeting(name))
                .WithListOptions("Menu", "Select a Menu item", options);

            return payload;
        }
    }
}