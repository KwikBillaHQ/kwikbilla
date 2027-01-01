using KwikBilla.Application.Orders;

namespace KwikBilla.Application.Common.Models.Documents
{
    public record InvoicePdf(string InvoiceId, 
        string BusinessName, 
        string CustomerName,
        string Currency, 
        DateTime Date, 
        List<ReviewLine> Lines, 
        decimal DeliveryFee,
        decimal Total, 
        byte[]? Logo = null, 
        bool Paid = false, 
        byte[]? Qr = null);
}