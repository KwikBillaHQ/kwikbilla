using System.Text.Json.Serialization;

namespace KwikBilla.Application.Orders.AcceptOrder
{
    public record AcceptOrderCommand(decimal DeliveryFee)
    {
        [JsonIgnore] public Guid OrderId { get; init; }
    }
}