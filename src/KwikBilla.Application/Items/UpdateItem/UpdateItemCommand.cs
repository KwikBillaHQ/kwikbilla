using System.Text.Json.Serialization;

namespace KwikBilla.Application.Items.UpdateItem
{
    public record UpdateItemCommand(string Name, decimal Price, string? Description, bool IsAvailable)
    {
        [JsonIgnore] public Guid MerchantId { get; init; }
        [JsonIgnore] public Guid ItemId { get; init; }
    }
}