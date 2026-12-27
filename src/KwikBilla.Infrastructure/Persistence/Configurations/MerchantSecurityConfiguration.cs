using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KwikBilla.Infrastructure.Persistence.Configurations
{
    public class MerchantSecurityConfiguration : IEntityTypeConfiguration<MerchantSecurity>
    {
        public void Configure(EntityTypeBuilder<MerchantSecurity> builder)
        {
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.PinHash).HasMaxLength(256).IsRequired();

            builder.HasOne<Merchant>()
                .WithOne()
                .HasForeignKey<MerchantSecurity>(x => x.MerchantId);
        }
    }
}