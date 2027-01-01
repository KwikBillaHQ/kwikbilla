namespace KwikBilla.Application.Orders
{
    public record OrderDto(Guid Id, 
        string PublicId, 
        string CustomerName, 
        string CustomerPhone, 
        string? Note, 
        DateTime CreatedAt, 
        decimal Total, 
        List<OrderItemDto> Items);
}