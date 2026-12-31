using KwikBilla.Domain.Common;

namespace KwikBilla.Domain.Entities
{
    public class OrderSession : BaseEntity
    {
        public Guid ConversationId { get; private set; }
        public Guid MerchantId { get; private set; }
        public Guid? OrderId { get; private set; }

        private OrderSession() { }

        public static OrderSession Create(Guid conversationId, Guid merchantId) =>
            new() { ConversationId = conversationId, MerchantId = merchantId };

        public void Complete(Guid orderId) => OrderId = orderId;
    }
}