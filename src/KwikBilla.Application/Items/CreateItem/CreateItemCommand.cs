using System.Text.Json.Serialization;

namespace KwikBilla.Application.Items.CreateItem
{
    public record CreateItemCommand(string Name, decimal Price, string? Description)
    {
        [JsonIgnore] public Guid MerchantId { get; init; }
    }
}