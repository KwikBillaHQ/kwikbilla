namespace KwikBilla.Application.Common.Models.Paystack
{
    public class PaystackChargeRequest
    {
        public string Email { get; set; } = default!;
        public decimal Amount { get; set; }
        public string Reference { get; set; } = default!;
        public string SubAccountCode { get; set; } = default!;

        public static PaystackChargeRequest Create(string email, 
            decimal amount, 
            string reference, 
            string subAccount) => new()
        {
            Email = email,
            Amount = amount,
            Reference = reference,
            SubAccountCode = subAccount
        };
    }
}