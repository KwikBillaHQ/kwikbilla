using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Common.Extensions;

namespace KwikBilla.Domain.Entities
{
    public class Invoice : BaseEntity
    {
        public string PublicId { get; private set; } = PublicIdGenerator.Invoice();
        public Guid MerchantId { get; private set; }
        public Guid OrderId { get; private set; }
        public string CustomerPhone { get; private set; } = null!;
        public string CustomerName { get; private set; } = null!;
        public decimal Amount { get; private set; }
        public InvoiceStatus Status { get; private set; } = InvoiceStatus.Unpaid;
        public string? PaymentUrl { get; private set; }
        public DateTime? SentAt { get; private set; }
        public int SendAttempts { get; private set; }
        public DateTime? NextSendAt { get; private set; }

        private Invoice() { }

        public static Invoice Create(Guid merchantId, Guid orderId,
            string phone, string name, decimal amount) => new()
            {
                MerchantId = merchantId,
                OrderId = orderId,
                CustomerPhone = phone,
                CustomerName = name,
                Amount = amount
            };

        public void SetPaymentUrl(string url) => PaymentUrl = url;

        public void MarkSent() => SentAt = DateTime.UtcNow;

        public void RecordSendFailure()
        {
            SendAttempts++;
            NextSendAt = DateTime.UtcNow.AddMinutes(2 * SendAttempts);
        }
    }
}