using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KwikBilla.Infrastructure.Persistence.Configurations
{
    public class OrderSessionConfiguration : IEntityTypeConfiguration<OrderSession>
    {
        public void Configure(EntityTypeBuilder<OrderSession> builder)
        {
            //builder.Property(x => x.Id).ValueGeneratedNever();

            //builder.HasOne<Conversation>()
            //    .WithOne()
            //    .HasForeignKey<OrderSession>(x => x.ConversationId);

            //builder.HasOne<Merchant>()
            //    .WithMany()
            //    .HasForeignKey(x => x.MerchantId)
            //    .OnDelete(DeleteBehavior.Restrict);

            //builder.HasOne<Order>()
            //    .WithOne()
            //    .HasForeignKey<OrderSession>(x => x.OrderId)
            //    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}