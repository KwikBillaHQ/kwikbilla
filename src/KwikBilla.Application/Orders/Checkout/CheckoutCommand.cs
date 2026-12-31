using KwikBilla.Application.Orders;
using System.Text.Json.Serialization;

namespace KwikBilla.Application.Orders.Checkout
{
    public record CheckoutCommand(string CustomerName, string? Note, List<CartLine> Items)
    {
        [JsonIgnore] public string StoreId { get; init; } = "";
    }
}
