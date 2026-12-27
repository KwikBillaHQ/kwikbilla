using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KwikBilla.Infrastructure.Persistence.Configurations
{
    public class PayoutAccountConfiguration : IEntityTypeConfiguration<PayoutAccount>
    {
        public void Configure(EntityTypeBuilder<PayoutAccount> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.BankCode).HasMaxLength(20);
            builder.Property(x => x.BankName).HasMaxLength(100);
            builder.Property(x => x.AccountNumber).HasMaxLength(20);
            builder.Property(x => x.AccountName).HasMaxLength(200);
            builder.Property(x => x.SubaccountCode).HasMaxLength(100);

            builder.HasIndex(x => x.SubaccountCode).IsUnique();
            builder.HasIndex(x => x.NextSubaccountAttemptAt)
                .HasFilter("\"SubaccountCode\" IS NULL AND \"SubaccountAttempts\" < 5");
        }
    }
}