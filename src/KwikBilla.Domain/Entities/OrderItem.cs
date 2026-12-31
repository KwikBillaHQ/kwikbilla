using KwikBilla.Domain.Common;

namespace KwikBilla.Domain.Entities
{
    public class OrderItem : BaseEntity
    {
        public Guid OrderId { get; private set; }
        public Guid ItemId { get; private set; }
        public string Name { get; private set; } = null!;
        public decimal UnitPrice { get; private set; }
        public int Quantity { get; private set; }

        private OrderItem() { }

        public static OrderItem Create(Guid orderId, Item item, int quantity) => new()
        {
            OrderId = orderId,
            ItemId = item.Id,
            Name = item.Name,
            UnitPrice = item.Price,
            Quantity = quantity
        };
    }
}