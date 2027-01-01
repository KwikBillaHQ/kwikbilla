namespace KwikBilla.Application.Common.Models.Paystack
{
    public class PaystackEvents
    {
        public const string ChargeSuccess = "charge.success";
        public const string ChargeFailed = "charge.failed";
        public const string RefundProcessed = "refund.processed";
        public const string RefundFailed = "refund.failed";
    }
}