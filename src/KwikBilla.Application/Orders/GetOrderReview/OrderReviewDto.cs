namespace KwikBilla.Application.Orders.GetOrderReview
{
    public record OrderReviewDto(string PublicId, 
        string CustomerName, 
        string? Note,
        string Status, 
        string Currency, 
        decimal Total, 
        List<ReviewLine> Items);
}