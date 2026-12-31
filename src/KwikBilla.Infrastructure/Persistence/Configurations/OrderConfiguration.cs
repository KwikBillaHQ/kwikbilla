using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KwikBilla.Infrastructure.Persistence.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.PublicId).HasMaxLength(12).IsRequired();
            builder.Property(x => x.CustomerPhone).HasMaxLength(20).IsRequired(false);
            builder.Property(x => x.CustomerName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Note).HasMaxLength(500);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            builder.Property(x => x.DeliveryFee).HasPrecision(18, 2);
            builder.HasIndex(x => x.PublicId).IsUnique();
            builder.HasIndex(x => new { x.MerchantId, x.Status });
            builder.HasOne<Merchant>().WithMany().HasForeignKey(x => x.MerchantId);
            builder.HasMany(x => x.Items).WithOne().HasForeignKey(x => x.OrderId);
        }
    }
}