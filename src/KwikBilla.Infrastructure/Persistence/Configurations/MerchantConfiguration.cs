using KwikBilla.Domain.Entities;
using KwikBilla.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KwikBilla.Infrastructure.Persistence.Configurations
{
    public class MerchantConfiguration : IEntityTypeConfiguration<Merchant>
    {
        public void Configure(EntityTypeBuilder<Merchant> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.WhatsAppNumber).HasMaxLength(20).IsRequired();
            builder.Property(x => x.PublicId).HasMaxLength(10).IsRequired();
            builder.Property(x => x.BusinessName).HasMaxLength(200);
            builder.Property(x => x.CountryCode)
                .HasConversion<string>()
                .HasMaxLength(2)
                .IsRequired();

            builder.HasIndex(x => x.WhatsAppNumber).IsUnique();
            builder.HasIndex(x => x.PublicId).IsUnique();

            builder.HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<Merchant>(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Settings)
                .WithOne()
                .HasForeignKey<MerchantSettings>(x => x.MerchantId);

            builder.HasOne(x => x.PayoutAccount)
                .WithOne()
                .HasForeignKey<PayoutAccount>(x => x.MerchantId);
        }
    }
}
