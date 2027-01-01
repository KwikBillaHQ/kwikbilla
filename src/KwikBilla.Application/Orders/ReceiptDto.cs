namespace KwikBilla.Application.Orders
{
    public record ReceiptDto(string InvoiceId, 
        string BusinessName, 
        string Currency, 
        decimal Amount, 
        DateTime PaidAt);
}