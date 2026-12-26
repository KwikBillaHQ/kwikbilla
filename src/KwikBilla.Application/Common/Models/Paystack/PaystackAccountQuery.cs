namespace KwikBilla.Application.Common.Models.Paystack
{
    public class PaystackAccountQuery
    {
        public string AccountNumber { get; set; } = default!;
        public string BankCode { get; set; } = default!;
    }
}