using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Common.Extensions;

namespace KwikBilla.Domain.Entities
{
    public class Order : BaseEntity
    {
        public string PublicId { get; private set; } = PublicIdGenerator.Order();
        public Guid MerchantId { get; private set; }
        public string CustomerPhone { get; private set; } = null!;
        public string CustomerName { get; private set; } = null!;
        public string? Note { get; private set; }
        public OrderStatus Status { get; private set; }
        public decimal DeliveryFee { get; private set; }
        public DateTime? FulfilledAt { get; private set; }
        public decimal? PaystackFee { get; private set; }
        public decimal? MerchantShare { get; private set; }
        public List<OrderItem> Items { get; private set; } = [];
        public decimal Total => Items.Sum(i => i.UnitPrice * i.Quantity) + DeliveryFee;

        private Order() { }

        public static Order Create(Guid merchantId, string name, string? note) =>
            new() { MerchantId = merchantId, CustomerName = name, Note = note, Status = OrderStatus.AwaitingConfirmation };

        public static Order CreateByMerchant(Guid merchantId, string phone,
            string name, decimal deliveryFee) => new()
            {
                MerchantId = merchantId,
                CustomerPhone = phone,
                CustomerName = name,
                DeliveryFee = deliveryFee,
                Status = OrderStatus.Accepted
            };

        public void AddItem(Item item, int quantity) =>
            Items.Add(OrderItem.Create(Id, item, quantity));

        public void Accept(decimal deliveryFee)
        {
            EnsurePending();
            DeliveryFee = deliveryFee;
            Status = OrderStatus.Accepted;
        }

        public void Confirm(string phone)
        {
            CustomerPhone = phone;
            Status = OrderStatus.Pending;
        }

        public void MarkPaid()
        {
            Status = OrderStatus.Paid;
        }

        public void Reject()
        {
            EnsurePending();
            Status = OrderStatus.Rejected;
        }

        private void EnsurePending()
        {
            if (Status != OrderStatus.Pending)
                throw new ConflictException("This order has already been handled");
        }

        public void Fulfil()
        {
            if (Status != OrderStatus.Paid)
                throw new ConflictException("Only paid orders can be fulfilled");
            Status = OrderStatus.Fulfilled;
            FulfilledAt = DateTime.UtcNow;
        }

        public void SetSettlement(long feeKobo, long shareKobo)
        {
            PaystackFee = feeKobo / 100m;
            MerchantShare = shareKobo / 100m;
        }
    }
}