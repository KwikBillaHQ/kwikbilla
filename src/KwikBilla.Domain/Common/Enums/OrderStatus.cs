namespace KwikBilla.Domain.Common.Enums
{
    public enum OrderStatus 
    { 
        Pending = 1, 
        Accepted, 
        Rejected, 
        Cancelled, 
        Paid, 
        AwaitingConfirmation,
        Fulfilled
    }
}