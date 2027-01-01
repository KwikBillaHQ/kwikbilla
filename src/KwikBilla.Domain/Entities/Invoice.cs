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
        public DateTime? ReceiptSentAt { get; private set; }
        public DateTime? NextReceiptSentAt { get; private set; }
        public int ReceiptSentAttempts { get; private set; }
        public DateTime? PaidAt { get; private set; }
        public DateTime? MerchantNotifiedAt { get; private set; }
        public int MerchantNotifyAttempts { get; private set; }
        public DateTime? NextMerchantNotifyAt { get; private set; }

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

        public void MarkPaid()
        {
            Status = InvoiceStatus.Paid;
            PaidAt = DateTime.UtcNow;
        }

        public void SetPaymentUrl(string url) => PaymentUrl = url;

        public void MarkSent() => SentAt = DateTime.UtcNow;

        public void RecordSendFailure()
        {
            SendAttempts++;
            NextSendAt = DateTime.UtcNow.AddMinutes(2 * SendAttempts);
        }

        public void MarkReceiptSent() => ReceiptSentAt = DateTime.UtcNow;

        public void RecordReceiptSendFailure()
        {
            ReceiptSentAttempts++;
            NextReceiptSentAt = DateTime.UtcNow.AddMinutes(2 * ReceiptSentAttempts);
        }

        public void MarkMerchantNotified() => MerchantNotifiedAt = DateTime.UtcNow;

        public void RecordMerchantNotifyFailure()
        {
            MerchantNotifyAttempts++;
            NextMerchantNotifyAt = DateTime.UtcNow.AddMinutes(MerchantNotifyAttempts * 2);
        }
    }
}