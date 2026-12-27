using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KwikBilla.Infrastructure.Persistence.Configurations
{
    public class ItemConfiguration : IEntityTypeConfiguration<Item>
    {
        public void Configure(EntityTypeBuilder<Item> builder)
        {
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.Property(x => x.Price).HasPrecision(18, 2);
            builder.HasIndex(x => new { x.MerchantId, x.IsAvailable });
            builder.Property(x => x.ImageUrl).HasMaxLength(500);
            builder.HasOne<Merchant>().WithMany().HasForeignKey(x => x.MerchantId);
            builder.Property(x => x.PublicId).HasMaxLength(12).IsRequired();
            builder.HasIndex(x => x.PublicId).IsUnique();
        }
    }
}