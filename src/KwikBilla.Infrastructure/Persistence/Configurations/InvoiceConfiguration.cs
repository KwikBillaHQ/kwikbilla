using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KwikBilla.Infrastructure.Persistence.Configurations
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.PublicId).HasMaxLength(12).IsRequired();
            builder.Property(x => x.CustomerPhone).HasMaxLength(20).IsRequired();
            builder.Property(x => x.CustomerName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Amount).HasPrecision(18, 2);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            builder.Property(x => x.PaymentUrl).HasMaxLength(500);
            builder.HasIndex(x => x.PublicId).IsUnique();
            builder.HasIndex(x => x.OrderId).IsUnique();
            builder.HasOne<Merchant>().WithMany().HasForeignKey(x => x.MerchantId);
            builder.HasOne<Order>().WithOne().HasForeignKey<Invoice>(x => x.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => x.NextSendAt)
                .HasFilter("\"SentAt\" IS NULL AND \"SendAttempts\" < 5");
            builder.HasIndex(x => x.NextReceiptSentAt)
               .HasFilter("\"ReceiptSentAt\" IS NULL AND \"ReceiptSentAttempts\" < 5");
            builder.HasIndex(x => x.NextMerchantNotifyAt)
               .HasFilter("\"MerchantNotifiedAt\" IS NULL AND \"MerchantNotifyAttempts\" < 5");
        }
    }
}