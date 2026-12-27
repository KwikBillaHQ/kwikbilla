namespace KwikBilla.Application.Items
{
    public record ItemDto(Guid Id, string Name, string? Description, decimal Price, string? ImageUrl, bool IsAvailable);
}