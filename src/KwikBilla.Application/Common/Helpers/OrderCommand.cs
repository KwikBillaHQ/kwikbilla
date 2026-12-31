using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Application.Common.Helpers
{
    public static class OrderCommand
    {
        public static string Build(OrderAction action, string orderId) =>
            $"order:{action.ToString().ToLowerInvariant()}:{orderId}";

        public static bool TryParse(string? payload, out OrderAction action, out string orderId)
        {
            action = default;
            orderId = "";

            var parts = payload?.Split(':');
            if (parts is not ["order", var verb, var id]
                || !Enum.TryParse(verb, ignoreCase: true, out action)
                || !Enum.IsDefined(action))
                return false;

            orderId = id;
            return true;
        }
    }
}