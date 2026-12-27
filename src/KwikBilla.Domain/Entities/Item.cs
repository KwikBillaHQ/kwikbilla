using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Extensions;

namespace KwikBilla.Domain.Entities
{
    public class Item : BaseEntity
    {
        public Guid MerchantId { get; private set; }
        public string Name { get; private set; } = null!;
        public string? Description { get; private set; }
        public decimal Price { get; private set; }
        public bool IsAvailable { get; private set; } = true;
        public string? ImageUrl { get; private set; }
        public string PublicId { get; private set; } = PublicIdGenerator.Item();

        private Item() { }

        public static Item Create(Guid merchantId, string name, decimal price,
            string? description) => new()
            {
                MerchantId = merchantId,
                Name = name,
                Price = price,
                Description = description
            };

        public void Update(string name, decimal price, string? description) =>
            (Name, Price, Description) = (name, price, description);

        public void SetAvailability(bool available) => IsAvailable = available;
        public void SetImage(string url) => ImageUrl = url;
    }
}